$ErrorActionPreference='Stop'
$d="$PSScriptRoot/../IntegratedTownOfUs/Modules/DraftMode"
function Check($file,$pattern) {if(!(Get-Content "$d/$file.cs" -Raw).Contains($pattern)){throw "$file missing $pattern"}}
Check DraftRPCS 'turn != DraftManager.CurrentTurnNumber'
Check DraftRPCS 'data.TurnNumber < DraftManager.CurrentTurnNumber'
Check DraftRPCS 'RpcSubmitPick(PlayerControl.LocalPlayer, index, roleId, DraftManager.CurrentTurnNumber)'
Check DraftApplier 'PendingDraftStates = slotStates.Where'
Check DraftApplier 'player.RpcSetRole((RoleTypes)state.ChosenRoleId, true)'
Check DraftManager 'DraftApplier.PendingDraftStates.Clear()'
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftRecapScreen.cs").Replace("`r`n","`n")))) -ne '3757800fbc4dbfde3cf9dcedfaae98df4521b265654ed2cf4fa0fa824954943a'){throw 'Mira UI drift: DraftRecapScreen.cs'}
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftRoleCard.cs").Replace("`r`n","`n")))) -ne '0893e5d04a6dbe67b215a2e7bf98805fd0391eec35eb4ee00902cb441cc18b4f'){throw 'Mira UI drift: DraftRoleCard.cs'}
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftSelectionMinigame.cs").Replace("`r`n","`n")))) -ne '9a08e634cd24477a5980948682708d1b97624de40b0b2e551806984b5af15e19'){throw 'Mira UI drift: DraftSelectionMinigame.cs'}
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftSidebarManager.cs").Replace("`r`n","`n")))) -ne '2d3f63d69c53e0346d448581a08bf9266301193eb3c1b435c3104fc1c91a638b'){throw 'Mira UI drift: DraftSidebarManager.cs'}
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftStatusOverlay.cs").Replace("`r`n","`n")))) -ne '1bfdc088866320b5c6361fb80c66686d6f388d75b263a7bb6def2f0a60dae745'){throw 'Mira UI drift: DraftStatusOverlay.cs'}
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftTicker.cs").Replace("`r`n","`n")))) -ne '33002b6404e91a2be2b86ca57078e7bee514f06ab09f5c25424fa1192fb51882'){throw 'Mira UI drift: DraftTicker.cs'}
if([Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes([IO.File]::ReadAllText("$d/UI/DraftUiManager.cs").Replace("`r`n","`n")))) -ne '81db81279d5e5fa373412ccce09db2de1d5d70e8b8413057f5c040cdd3c2fc4a'){throw 'Mira UI drift: DraftUiManager.cs'}

# Approved lifecycle fixes keep the Mira layout while waiting for HUD initialization.
Check UI/DraftSelectionMinigame 'Coroutines.Start(Instance.CoBuildWhenReady())'
Check UI/DraftSelectionMinigame '_screenRoot.SetActive(true)'
Check UI/DraftSelectionMinigame 'rolesHolder!.gameObject.SetActive(true)'
Check UI/DraftStatusOverlay 'GameState != InnerNet.InnerNetClient.GameStates.Joined'
