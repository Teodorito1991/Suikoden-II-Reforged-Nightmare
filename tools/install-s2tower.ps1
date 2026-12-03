param(
 [Parameter(Mandatory)][string]$ArchivePath,
 [Parameter(Mandatory)][string]$GamePath
)
$ErrorActionPreference='Stop'
# Dependency supplied by the owner from its original author. Never download,
# redistribute or edit the DLL, pack, artwork or scripts here.
$expected='48C36C9712560AFCE28558086549F2462121782FF236A09F84B87A47B7F155FF'
if((Get-FileHash -LiteralPath $ArchivePath).Hash -ne $expected){throw 'Use the reviewed, unmodified S2Tower 0.9.0 archive from Nexus mod 34.'}
$game=(Resolve-Path -LiteralPath $GamePath).Path
if(!(Test-Path -LiteralPath (Join-Path $game 'Suikoden I and II HD Remaster.exe')) -or !(Test-Path -LiteralPath (Join-Path $game 'BepInEx/core/BepInEx.Core.dll'))){throw 'Not a supported BepInEx game folder.'}
$exe=Join-Path $game 'Suikoden I and II HD Remaster.exe'
if(Get-CimInstance Win32_Process | Where-Object {$_.ExecutablePath -and $_.ExecutablePath.Equals($exe,[StringComparison]::OrdinalIgnoreCase)}){throw 'Close this game normally before installing the dependency.'}
$plugin=Join-Path $game 'BepInEx/plugins/S2Tower'
if(Test-Path -LiteralPath $plugin){throw 'S2Tower folder already exists. Refusing to replace existing dependency files.'}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive=[IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $ArchivePath).Path)
try {
 if($archive.Entries.Count -ne 20){throw 'Unexpected dependency file count.'}
 foreach($entry in $archive.Entries){
  if(!$entry.FullName.StartsWith('BepInEx/plugins/S2Tower/',[StringComparison]::Ordinal) -or $entry.Length -gt 16777216){throw 'Unexpected archive entry.'}
  $target=[IO.Path]::GetFullPath((Join-Path $game $entry.FullName))
  if(!$target.StartsWith($plugin+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Archive path escapes dependency folder.'}
 }
 foreach($entry in $archive.Entries){
  $target=Join-Path $game $entry.FullName
  [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target))|Out-Null
  [IO.Compression.ZipFileExtensions]::ExtractToFile($entry,$target,$false)
 }
} finally {$archive.Dispose()}
$cfg=Join-Path $game 'BepInEx/config/dimir.s2tower.cfg'
if(!(Test-Path -LiteralPath $cfg)){
 $text=@'
[Tower]
UnlockRule = Always
Bosses = 17,18,4,66,14,50
RoomArt = true
[TrialRoad]
BorrowNorthSparrowPassArt = true
[Debug]
Warps = false
Trace = false
OneHitKills = false
'@
 [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($cfg))|Out-Null
 [IO.File]::WriteAllText($cfg,$text,[Text.UTF8Encoding]::new($false))
} else {Write-Output 'Existing S2Tower configuration preserved; verify RoomArt=true and debug options=false.'}
Write-Output 'Installed unmodified S2Tower 0.9.0 by dimirkoden. Travel to the cave in Sajah for the walkable dungeon. No saves or other plugins changed.'
