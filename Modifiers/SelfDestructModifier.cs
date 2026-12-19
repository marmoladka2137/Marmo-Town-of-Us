using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game;
using UnityEngine;
namespace TouMarmo.Modifiers;
public sealed class SelfDestructModifier:TouGameModifier
{
    public override string IdPrefix=>"TouMarmo.Modifier";
    public override string IdPart=>"SelfDestruct";
    public override string ModifierName=>"Self-Destruct";
    public override string ModifierNameLocale=>"TouMarmo.Modifier.SelfDestruct";
    public override string ModifierMedDescriptionLocale=>"TouMarmo.Modifier.SelfDestruct.MedDescription";
    public override string ModifierWikiDescriptionLocale=>"TouMarmo.Modifier.SelfDestruct.WikiDescription";
    public override ModifierFaction FactionType=>ModifierFaction.Impostor;
    public override bool PreventsOtherModifiers=>false;
    public override bool HideFromGuessing=>false;
    public override LoadableAsset<Sprite>? ModifierIcon=>WesternAssets.SelfDestruct;
    public override ModifierUiConfiguration Configuration=>new(TownOfUs.TownOfUsColors.Impostor,
        TmpSpriteUtils.CreateSpriteAsset(WesternAssets.SelfDestruct.LoadAsset(),"TouMarmo.Modifier.SelfDestruct",1.45f));
    public override int GetAssignmentChance()=>(int)OptionGroupSingleton<SelfDestructOptions>.Instance.Chance.Value;
    public override int GetAmountPerGame()=>(int)OptionGroupSingleton<SelfDestructOptions>.Instance.Amount.Value;
    public override bool IsModifierValidOn(RoleBehaviour role)=>role&&role.IsImpostor()&&base.IsModifierValidOn(role);
    public override string GetDescription()=>"Activate your self-destruct sequence and eliminate everyone within the explosion radius, including yourself.";
}
