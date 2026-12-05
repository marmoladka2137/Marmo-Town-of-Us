using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Utilities;
using TownOfUs.Modules;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;
using UnityEngine;

namespace TownOfUs.Buttons.Crewmate;

public sealed class SentryPlaceCameraButton : TownOfUsRoleButton<SentryRole>, IAftermathableButton, ILegacyCapable
{
    public override string Name => MiraLocaleManager.Get("TownOfUsMira.Role.SentryPlaceCamera", "Deploy");
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;
    public override Color TextOutlineColor => TownOfUsColors.Sentry;
    public override float Cooldown => Math.Clamp(OptionGroupSingleton<SentryOptions>.Instance.PlacementCooldown + MapCooldown, 5f, 120f);
    public override float EffectDuration
    {
        get
        {
            var options = OptionGroupSingleton<SentryOptions>.Instance;
            return options.DeployedCamerasVisibility is SentryDeployedCamerasVisibility.Immediately
                ? Math.Clamp(options.CamerasVisibleAfter.Value, 0f, 10f) + 0.001f
                : 3.001f;
        }
    }
    public override int MaxUses => (int)OptionGroupSingleton<SentryOptions>.Instance.InitialCameras.Value;
    public override LoadableAsset<Sprite> Sprite => LegacyAssets.IsLegacy ? LegacyCrewAssets.DeployCamSprite : TouCrewAssets.DeployCamSprite;
    public override bool ZeroIsInfinite { get; set; } = true;
    public int ExtraUses { get; set; }

    public override bool Enabled(RoleBehaviour? role)
    {
        if (role is not SentryRole sentryRole)
        {
            return false;
        }

        if (PlacementInProgress)
        {
            return true;
        }

        if (!sentryRole.CompletedAllTasks)
        {
            return true;
        }

        if (!LimitedUses)
        {
            return true;
        }

        return UsesLeft > 0;
    }

    public bool PlacementInProgress => EffectActive || SavedPos.HasValue;
    public Vector3? SavedPos { get; set; }
    private RoleBehaviour? placementRole;
    private static float _lastMaxPlacedNotifyTime;

    private static bool IsAtMaxPlaced(SentryOptions options)
    {
        return options.MaxCamerasPlaced > 0 && SentryRole.Cameras.Count >= (int)options.MaxCamerasPlaced;
    }

    public void AftermathHandler()
    {
        ClickHandler();
    }

    public override void ClickHandler()
    {
        var options = OptionGroupSingleton<SentryOptions>.Instance;
        if (!CanClick())
        {
            return;
        }
        if (IsAtMaxPlaced(options))
        {
            if (Time.time - _lastMaxPlacedNotifyTime > 2f)
            {
                _lastMaxPlacedNotifyTime = Time.time;

                var max = (int)options.MaxCamerasPlaced;
                var count = SentryRole.Cameras.Count;
                var text = MiraLocaleManager
                    .Get("TownOfUsMira.Role.SentryMaxCamerasReached", "Max cameras placed (<count>/<max>).")
                    .Replace("<count>", $"{count}")
                    .Replace("<max>", $"{max}");

                var notif = Helpers.CreateAndShowNotification(
                    $"<b>{TownOfUsColors.Sentry.ToTextColor()}{text}</color></b>",
                    Color.white,
                    new Vector3(0f, 1f, -20f),
                    spr: TouRoleIcons.Sentry.LoadAsset());
                notif.AdjustNotification();
                TouAudio.PlaySound(TouAudio.DenySound, 0.3f);
            }

            return;
        }

        base.ClickHandler();
    }

    public override bool CanUse()
    {
        if (!base.CanUse())
        {
            return false;
        }

        var options = OptionGroupSingleton<SentryOptions>.Instance;
        if (IsInDisabledRoom(PlayerControl.LocalPlayer.transform.position, options))
        {
            return false;
        }

        if (IsAtMaxPlaced(options)) return true;

        var hits = Physics2D.OverlapBoxAll(PlayerControl.LocalPlayer.transform.position, Vector2.one * 0.5f, 0);
        hits = hits.Where(c =>
                        (c.name.Contains("Vent") || c.name.Contains("Door") || !c.isTrigger) &&
            c.gameObject.layer != 8 &&
            c.gameObject.layer != 5).ToArray();

        var noConflict = !PhysicsHelpers.AnythingBetween(PlayerControl.LocalPlayer.Collider,
            PlayerControl.LocalPlayer.Collider.bounds.center, PlayerControl.LocalPlayer.transform.position,
            Constants.ShipAndAllObjectsMask,
            false);

        return hits.Count == 0 && noConflict && !ModCompatibility.GetPlayerElevator(PlayerControl.LocalPlayer).Item1;
    }

    private static bool IsInDisabledRoom(Vector3 position, SentryOptions options)
    {
        var count = (int)options.BlindspotsCount.Value;
        if (count <= 0)
        {
            return false;
        }

        var roomId = GetRoomId(position);
        var selectedRooms = new[]
        {
            (SystemTypes)options.Blindspot1Room.Value,
            (SystemTypes)options.Blindspot2Room.Value,
            (SystemTypes)options.Blindspot3Room.Value,
            (SystemTypes)options.Blindspot4Room.Value,
            (SystemTypes)options.Blindspot5Room.Value,
            (SystemTypes)options.Blindspot6Room.Value,
            (SystemTypes)options.Blindspot7Room.Value,
            (SystemTypes)options.Blindspot8Room.Value,
            (SystemTypes)options.Blindspot9Room.Value,
            (SystemTypes)options.Blindspot10Room.Value,
        };

        var limit = Math.Clamp(count, 0, selectedRooms.Length);
        for (var i = 0; i < limit; i++)
        {
            if (selectedRooms[i] == roomId)
            {
                return true;
            }
        }

        return false;
    }

    private static SystemTypes GetRoomId(Vector3 position)
    {
        if (!ShipStatus.Instance)
        {
            return SystemTypes.Outside;
        }

        var rooms = ShipStatus.Instance.FastRooms;
        if (rooms != null)
        {
            foreach (var room in rooms.Values)
            {
                if (room != null && room.roomArea != null && room.roomArea.OverlapPoint(position))
                {
                    return room.RoomId;
                }
            }
        }

        return SystemTypes.Outside;
    }

    protected override void OnClick()
    {
        SavedPos = PlayerControl.LocalPlayer.transform.position;
        placementRole = PlayerControl.LocalPlayer.Data.Role;
    }

    public void CancelPlacement()
    {
        if (!SavedPos.HasValue) return;
        SavedPos = null;
        placementRole = null;
        EffectActive = false;
        SetTimer(Cooldown);
    }

    protected override void FixedUpdate(PlayerControl playerControl)
    {
        base.FixedUpdate(playerControl);
        if (SavedPos.HasValue && !TouMarmo.Modules.DelayedPlacement.CanFinish(playerControl, placementRole))
            CancelPlacement();
    }

    public override void OnEffectEnd()
    {
        base.OnEffectEnd();
        var saved = SavedPos;
        var ownerRole = placementRole;
        // Consume the pending position before emitting RPCs: completion is once-only.
        SavedPos = null;
        placementRole = null;
        if (!saved.HasValue || !TouMarmo.Modules.DelayedPlacement.CanFinish(PlayerControl.LocalPlayer, ownerRole)) return;

        var pos = saved.Value;
        var pos2D = new Vector2(pos.x, pos.y);
        SentryRole.RpcPlaceCamera(PlayerControl.LocalPlayer, pos2D);
        SentryRole.RpcRevealCamera(PlayerControl.LocalPlayer, pos2D, pos.z);
        TouAudio.PlaySound(TouAudio.SentryPlaceSound);
        RefreshPortableButtons();
    }

    private static void RefreshPortableButtons()
    {
        if (PlayerControl.LocalPlayer?.Data?.Role is not SentryRole role) return;
        CustomButtonSingleton<SentryPortableCameraButton>.Instance.SetActive(true, role);
        CustomButtonSingleton<SentryPortableCameraSecondaryButton>.Instance.SetActive(true, role);
    }
}
