$ErrorActionPreference='Stop'
$target=Join-Path ([IO.Path]::GetTempPath()) ('reforged-ascension-'+[Guid]::NewGuid().ToString('N'))
& (Join-Path $PSScriptRoot 'prepare-dunan-ascension.ps1') -OutputDirectory $target
$cfg=Get-Content (Join-Path $target 'BepInEx/config/nightmare.suikoden2.reforged.cfg') -Raw
$keys=@{}
foreach($line in ($cfg -split '\r?\n')){if($line -match '^([A-Za-z][A-Za-z0-9_]*) = (.*)$'){if($keys.ContainsKey($Matches[1])){throw "Duplicate option: $($Matches[1])"};$keys[$Matches[1]]=$Matches[2]}}
foreach($key in @('EnableDunanExpeditions','EnableReforgedTreasures','EnableRegionalTreasureTables','EnableBestiaryTreasureDiscovery','EnableApexTreasureBonuses','EnableRareTreasureNotifications','EnableArmyProgression','EnableDrillDirectives','EnableCrossTheaterSynergy','EnableTrueNightmareRework','EnableCombatCombos','EnableMomentumOverdrive','EnableTrainingNormalBuild','EnableTrainingChallenge','EnableTrainingWar2','EnableTrainingWar3','EnableTrainingVeteran','EnableTrainingRewards','EnableHallOfEchoes','EnableNightmareEchoes')){if($keys[$key] -ne 'true'){throw "Missing supported campaign system: $key"}}
foreach($key in @('EnableAntiOverlevelScaling','AllowAllDifficulties','EnableTrainingExtendedWars','EnableTrainingDefeatReturn','EnableExperimentalCastleRoomNpcs','EnableExperimentalSindarDungeonWarp','EnableBossProfiles','EnableScriptedBossOverrides','EnableDeveloperTools','EnableHuntDebugTools','RunCombatSelfTest','RunNativeWarSelfTest','EnableWarArena','UnlockAllBosses')){if($keys[$key] -ne 'false'){throw "Unsafe or unsupported option: $key"}}
foreach($key in @('TreasureDropRateMultiplier','RareTreasureWeightMultiplier','ExceptionalTreasureWeightMultiplier')){if($keys[$key] -ne '1'){throw "Unreviewed treasure weight: $key"}}
if($keys.HallUnlockPolicy -ne 'StoryProgression' -or $keys.RuneRecoveryMaxLevel -ne '2' -or $keys.PotchMultiplier -ne '1.00'){throw 'Normal campaign foundation differs.'}
foreach($line in Get-Content (Join-Path $target 'SHA256SUMS.txt')){$p=$line -split '  ',2;if($p.Count -ne 2 -or (Get-FileHash -LiteralPath (Join-Path $target $p[1])).Hash -ne $p[0]){throw 'Profile checksum mismatch'}}
$before=(Get-FileHash (Join-Path $target 'BepInEx/config/nightmare.suikoden2.reforged.cfg')).Hash
$refused=$false;try{& (Join-Path $PSScriptRoot 'prepare-dunan-ascension.ps1') -OutputDirectory $target}catch{$refused=$true}
if(!$refused -or $before -ne (Get-FileHash (Join-Path $target 'BepInEx/config/nightmare.suikoden2.reforged.cfg')).Hash){throw 'Existing output was overwritten'}
'PASS: Dunan Ascension selection, Normal/story gates, safe exclusions, baseline treasure weights, checksums and no-overwrite. Configuration evidence only.'
