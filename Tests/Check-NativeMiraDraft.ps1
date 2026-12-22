$ErrorActionPreference='Stop'
$d="$PSScriptRoot/../IntegratedTownOfUs/Modules/DraftMode"
function Check($file,$pattern) {if(!(Get-Content "$d/$file.cs" -Raw).Contains($pattern)){throw "$file missing $pattern"}}
Check DraftRPCS 'turn != DraftManager.CurrentTurnNumber'
Check DraftRPCS 'data.TurnNumber < DraftManager.CurrentTurnNumber'
Check DraftRPCS 'RpcSubmitPick(PlayerControl.LocalPlayer, index, roleId, DraftManager.CurrentTurnNumber)'
Check DraftApplier 'PendingDraftStates = slotStates.Select'
Check DraftApplier 'player.RpcSetRole((RoleTypes)roleId, true)'
Check DraftManager 'DraftApplier.PendingDraftStates.Clear()'
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftRecapScreen.cs").Replace("`r`n","`n")))) -ne '2eb366c7926615c861e2052b702c6c46cda573169c03a9f93242dfb322263869'){throw 'Mira UI drift: DraftRecapScreen.cs'}
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftRoleCard.cs").Replace("`r`n","`n")))) -ne 'ab4125ee673acd6c04fb008681a61ef509096c1c5b35e376860fd4144c68b696'){throw 'Mira UI drift: DraftRoleCard.cs'}
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftSelectionMinigame.cs").Replace("`r`n","`n")))) -ne '0c968c00c4dbe3c41169b631c012c008749dade24966ab171dd7577fe8d8dee1'){throw 'Mira UI drift: DraftSelectionMinigame.cs'}
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftSidebarManager.cs").Replace("`r`n","`n")))) -ne '3751750a0cd332c93f6c622bff4fa2056043c6d6395c3334422810b73d95050a'){throw 'Mira UI drift: DraftSidebarManager.cs'}
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftStatusOverlay.cs").Replace("`r`n","`n")))) -ne '21424fad5d3df7d3a58a99713730cd7eae8aa8a69ebfd8d2730fdb2bd55d0327'){throw 'Mira UI drift: DraftStatusOverlay.cs'}
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftTicker.cs").Replace("`r`n","`n")))) -ne '33002b6404e91a2be2b86ca57078e7bee514f06ab09f5c25424fa1192fb51882'){throw 'Mira UI drift: DraftTicker.cs'}
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftUiManager.cs").Replace("`r`n","`n")))) -ne 'bbe71015299d915aec47913a37ad18cfc41fe6ddb207bbd73da91b7fe497b8f5'){throw 'Mira UI drift: DraftUiManager.cs'}

# Approved lifecycle fixes keep the Mira layout while waiting for HUD initialization.
Check UI/DraftSelectionMinigame 'Coroutines.Start(Instance.CoBuildWhenReady())'
Check UI/DraftSelectionMinigame '_screenRoot.SetActive(true)'
Check UI/DraftSelectionMinigame 'rolesHolder!.gameObject.SetActive(true)'
Check UI/DraftStatusOverlay 'GameState != InnerNet.InnerNetClient.GameStates.Joined'
