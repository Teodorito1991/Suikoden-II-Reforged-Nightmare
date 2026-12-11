$ErrorActionPreference='Stop'
$target=Join-Path ([IO.Path]::GetTempPath()) ('reforged-homecoming-'+[Guid]::NewGuid().ToString('N'))
& (Join-Path $PSScriptRoot 'prepare-homecoming.ps1') -OutputDirectory $target
$root=Join-Path $target 'BepInEx/config'
$cfg=Get-Content (Join-Path $root 'nightmare.suikoden2.reforged.cfg') -Raw
$keys=@{}
foreach($line in ($cfg -split '\r?\n')){
 if($line -match '^([A-Za-z][A-Za-z0-9_]*) = (.*)$'){
  if($keys.ContainsKey($Matches[1])){throw "Duplicate option: $($Matches[1])"}
  $keys[$Matches[1]]=$Matches[2]
 }
}
foreach($key in @('EnableReforgedTreasures','EnableRegionalTreasureTables','EnableApexTreasureBonuses','EnableBestiaryTreasureDiscovery','EnableRareTreasureNotifications','EnableTrueNightmareRework','EnableCombatCombos','EnableWeaponMilestonePerks','EnableBossTelegraphs','EnableApexEncounters','EnableDesperationSurge','EnableMomentumOverdrive','EnableBattleTacticalHud','EnableArmyProgression','EnableDrillDirectives','EnableCrossTheaterSynergy','EnableFieldBounties','EnableHuntModifiers','EnableNightmareEchoes','EnableNightmareStoneRewards','EnableTrainingWar','EnableTrainingNormalBuild','EnableTrainingChallenge','EnableTrainingWar2','EnableTrainingWar3','EnableTrainingVeteran','EnableTrainingRewards')){
 if($keys[$key] -ne 'true'){throw "Missing campaign module: $key"}
}
foreach($key in @('EnableAntiOverlevelScaling','AllowAllDifficulties','EnableTrainingExtendedWars','EnableTrainingDefeatReturn','EnableExperimentalCastleRoomNpcs','EnableExperimentalSindarDungeonWarp','EnableBossProfiles','EnableScriptedBossOverrides','EnableDeveloperTools','EnableHuntDebugTools','RunCombatSelfTest','RunNativeWarSelfTest','EnableWarArena','UnlockAllBosses')){
 if($keys[$key] -ne 'false'){throw "Unsupported campaign option: $key"}
}
foreach($key in @('TreasureDropRateMultiplier','RareTreasureWeightMultiplier','ExceptionalTreasureWeightMultiplier')){if($keys[$key] -ne '1'){throw "Unexpected treasure weight: $key"}}
if($keys.RuneRecoveryMaxLevel -ne '2' -or $keys.HallUnlockPolicy -ne 'StoryProgression'){throw 'Native story gates or rune recovery changed.'}
$hunts=Get-Content (Join-Path $root 'ReforgedNightmare/hunt-catalogue.json') -Raw|ConvertFrom-Json
if(@($hunts.Hunts|Where-Object Enabled).Count -ne 10){throw 'Hunt selection incomplete.'}
if(@([regex]::Matches($cfg,'(?m)^EnableHall_[a-z_]+ = true')).Count -ne 14){throw 'Original Hall selection incomplete.'}
$s2=Get-Content (Join-Path $root 'dimir.s2tower.cfg') -Raw
foreach($key in @('Warps','Trace','OneHitKills')){if($s2 -notmatch "(?m)^$key = false\r?$"){throw "S2Tower debug option selected: $key"}}
if($s2 -notmatch '(?m)^RoomArt = true\r?$' -or $s2 -notmatch '(?m)^Bosses = 17,18,4,66,14,50\r?$'){throw 'S2Tower supported presentation/guardians changed.'}
foreach($line in Get-Content (Join-Path $target 'SHA256SUMS.txt')){
 $p=$line -split '  ',2
 if($p.Count -ne 2 -or (Get-FileHash -LiteralPath (Join-Path $target $p[1])).Hash -ne $p[0]){throw 'Homecoming output checksum mismatch.'}
}
$before=(Get-FileHash (Join-Path $root 'nightmare.suikoden2.reforged.cfg')).Hash
$refused=$false
try{& (Join-Path $PSScriptRoot 'prepare-homecoming.ps1') -OutputDirectory $target}catch{$refused=$true}
if(!$refused -or $before -ne (Get-FileHash (Join-Path $root 'nightmare.suikoden2.reforged.cfg')).Hash){throw 'Existing profile was overwritten.'}
'PASS: Homecoming content selection, Normal/story gates, debug exclusions, dependency settings, checksums and no-overwrite. Configuration evidence only.'
