$ErrorActionPreference='Stop'
$root=Join-Path ([IO.Path]::GetTempPath()) ('reforged-resurrection-'+[Guid]::NewGuid().ToString('N'))
& (Join-Path $PSScriptRoot 'prepare-resurrection-profiles.ps1') -OutputDirectory $root
foreach($profile in (Get-ChildItem -LiteralPath $root -Directory)) {
 $path=Join-Path $profile.FullName 'BepInEx/config/nightmare.suikoden2.reforged.cfg'
 $cfg=Get-Content -LiteralPath $path -Raw
 foreach($key in @('EnableDeveloperTools','EnableHuntDebugTools','RunCombatSelfTest','RunNativeWarSelfTest','EnableTrainingDefeatReturn')) {
  if($cfg -notmatch "(?m)^$key = false\r?$"){throw "Unsafe test profile: $key"}
 }
 $warp=$cfg -match '(?m)^EnableExperimentalSindarDungeonWarp = true\r?$'
 $room=$cfg -match '(?m)^EnableExperimentalCastleRoomNpcs = true\r?$'
 if($warp -and $room){throw 'Scene experiments cannot run together'}
 if($warp -ne ($profile.Name -eq 'C-dungeon-only-experiment') -or $room -ne ($profile.Name -eq 'C-room-only-experiment')) {throw 'Unexpected scene opt-in'}
 foreach($line in (Get-Content (Join-Path $profile.FullName 'SHA256SUMS.txt'))) {
  $parts=$line -split '  ',2
  if($parts.Length -ne 2 -or (Get-FileHash -LiteralPath (Join-Path $profile.FullName $parts[1])).Hash -ne $parts[0]){throw 'Stale profile checksum'}
 }
}
$before=(Get-FileHash -LiteralPath (Join-Path $root 'A-supported-campaign/BepInEx/config/nightmare.suikoden2.reforged.cfg')).Hash
$rejected=$false
try { & (Join-Path $PSScriptRoot 'prepare-resurrection-profiles.ps1') -OutputDirectory $root } catch { $rejected=$true }
if(!$rejected -or $before -ne (Get-FileHash -LiteralPath (Join-Path $root 'A-supported-campaign/BepInEx/config/nightmare.suikoden2.reforged.cfg')).Hash){throw 'Existing profile was overwritten'}
'PASS: eight repair profiles; scene separation, no developer cheats, current checksums and no overwrite. Configuration evidence only.'
