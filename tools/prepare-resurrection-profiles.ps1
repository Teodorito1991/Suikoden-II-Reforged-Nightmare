param([Parameter(Mandatory)][string]$OutputDirectory)
$ErrorActionPreference='Stop'
if (Test-Path -LiteralPath $OutputDirectory) { throw 'Use a new output directory; existing configurations are never overwritten.' }
$profiles=@{
 'A-supported-campaign'=@{}
 'B-combined-gameplay'=@{EnableArmyProgression=$true;EnableExpandedCastleNpcs=$true;EnableTrueNightmareRework=$true;EnableCombatCombos=$true;EnableWeaponMilestonePerks=$true;EnableBossTelegraphs=$true;EnableApexEncounters=$true;EnableDesperationSurge=$true;EnableMomentumOverdrive=$true;EnableFieldBounties=$true;EnableNightmareEchoes=$true}
 'C-dungeon-only-experiment'=@{EnableExperimentalSindarDungeonWarp=$true}
 'C-room-only-experiment'=@{EnableExpandedCastleNpcs=$true;EnableExperimentalCastleRoomNpcs=$true}
 'D-no-hall'=@{EnableHallOfEchoes=$false}
 'D-no-training'=@{EnableTrainingWar=$false;EnableTrainingNormalBuild=$false}
 'D-no-progression'=@{EnableArmyProgression=$false}
 'D-no-tactical-rework'=@{EnableTrueNightmareRework=$false}
}
foreach($name in ($profiles.Keys|Sort-Object)) {
 $target=Join-Path $OutputDirectory $name
 & (Join-Path $PSScriptRoot 'prepare-full-content.ps1') -OutputDirectory $target
 $path=Join-Path $target 'BepInEx/config/nightmare.suikoden2.reforged.cfg'
 $text=Get-Content -LiteralPath $path -Raw
 # Add explicit settings to their actual sections, not duplicate/ignored keys.
 $sections=@{'EnableArmyProgression'='Army Progression'}
 $castle=@('EnableExpandedCastleNpcs','EnableExperimentalSindarDungeonWarp','EnableExperimentalCastleRoomNpcs','EnableFieldBounties')
 $settings=@{EnableDeveloperTools=$false;EnableHuntDebugTools=$false;RunCombatSelfTest=$false;RunNativeWarSelfTest=$false;EnableExperimentalSindarDungeonWarp=$false;EnableExperimentalCastleRoomNpcs=$false;EnableTrainingDefeatReturn=$false;EnableAntiOverlevelScaling=$false}
 foreach($key in $profiles[$name].Keys){$settings[$key]=$profiles[$name][$key]}
 foreach($key in ($settings.Keys|Sort-Object)) {
  $line="$key = $($settings[$key].ToString().ToLowerInvariant())"
  $pattern='(?m)^'+[regex]::Escape($key)+' = [^\r\n]*'
  if([regex]::IsMatch($text,$pattern)){$text=[regex]::Replace($text,$pattern,$line);continue}
  $section=if($sections.ContainsKey($key)){$sections[$key]}elseif($castle -contains $key){'Castle Guild'}else{'Combat Reforged'}
  $header='(?m)^\['+[regex]::Escape($section)+'\]\r?$'
  if([regex]::IsMatch($text,$header)){$text=[regex]::Replace($text,$header,('$0'+"`n"+$line))}else{$text+="`n[$section]`n$line`n"}
 }
 Set-Content -LiteralPath $path -Value $text -Encoding utf8
 'Experimental C profiles exercise refusal: native scene admission remains unavailable pending rendered acceptance.' | Set-Content -LiteralPath (Join-Path $target 'EXPERIMENT-STATUS.txt')
 $lines=Get-ChildItem -LiteralPath $target -Recurse -File | Where-Object Name -ne 'SHA256SUMS.txt' | Sort-Object FullName | ForEach-Object {
  '{0}  {1}' -f (Get-FileHash -LiteralPath $_.FullName).Hash,([IO.Path]::GetRelativePath($target,$_.FullName).Replace('\','/'))
 }
 $lines | Set-Content -LiteralPath (Join-Path $target 'SHA256SUMS.txt') -Encoding utf8
}
'Profiles generated for validation only. No game or installed configuration was changed.'
