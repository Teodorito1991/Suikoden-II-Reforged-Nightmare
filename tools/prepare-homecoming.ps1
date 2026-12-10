param([Parameter(Mandatory)][string]$OutputDirectory)
$ErrorActionPreference='Stop'
# Generate a separate campaign proposal. Never discover/install into a game or
# overwrite an existing profile. Retain the accepted Full Content foundation.
& (Join-Path $PSScriptRoot 'prepare-full-content.ps1') -OutputDirectory $OutputDirectory
$root=[IO.Path]::GetFullPath($OutputDirectory)
$cfg=Join-Path $root 'BepInEx/config/nightmare.suikoden2.reforged.cfg'
$text=[IO.File]::ReadAllText($cfg)
$options=Get-Content (Join-Path $PSScriptRoot '../profiles/homecoming/options.json') -Raw | ConvertFrom-Json -AsHashtable
foreach($section in $options.Keys){foreach($key in $options[$section].Keys){
 $value=$options[$section][$key].ToString().ToLowerInvariant()
 $pattern='(?m)^'+[regex]::Escape($key)+' = .*\r?$'
 $count=[regex]::Matches($text,$pattern).Count
 if($count -gt 1){throw "Ambiguous existing profile key: $key"}
 if($count -eq 1){$text=[regex]::Replace($text,$pattern,"$key = $value")}
 else {
  $heading='(?m)^\['+[regex]::Escape($section)+'\]\r?$'
  if([regex]::IsMatch($text,$heading)){$text=[regex]::Replace($text,$heading,"[$section]`n$key = $value")}
  else {$text+="`n[$section]`n$key = $value`n"}
 }
}}
[IO.File]::WriteAllText($cfg,$text,[Text.UTF8Encoding]::new($false))
Copy-Item -LiteralPath (Join-Path $PSScriptRoot '../profiles/homecoming/dimir.s2tower.cfg') -Destination (Join-Path $root 'BepInEx/config/dimir.s2tower.cfg')
$lines=Get-ChildItem -LiteralPath $root -Recurse -File | Where-Object Name -ne 'SHA256SUMS.txt' | Sort-Object FullName | ForEach-Object {
 $relative=[IO.Path]::GetRelativePath($root,$_.FullName).Replace('\','/')
 '{0}  {1}' -f (Get-FileHash -LiteralPath $_.FullName).Hash,$relative
}
$lines | Set-Content -LiteralPath (Join-Path $root 'SHA256SUMS.txt') -Encoding utf8
'Homecoming profile generated separately. S2Tower assets are not included. No installed settings or saves changed.'
