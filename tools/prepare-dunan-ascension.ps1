param([Parameter(Mandatory)][string]$OutputDirectory)
$ErrorActionPreference='Stop'
# Configuration only: existing output, installed game and saves are untouched.
& (Join-Path $PSScriptRoot 'prepare-homecoming.ps1') -OutputDirectory $OutputDirectory
$root=[IO.Path]::GetFullPath($OutputDirectory)
$cfg=Join-Path $root 'BepInEx/config/nightmare.suikoden2.reforged.cfg'
$text=[IO.File]::ReadAllText($cfg)
$options=Get-Content (Join-Path $PSScriptRoot '../profiles/dunan-ascension/options.json') -Raw|ConvertFrom-Json -AsHashtable
foreach($section in $options.Keys){foreach($key in $options[$section].Keys){
 $value=$options[$section][$key].ToString().ToLowerInvariant()
 $pattern='(?m)^'+[regex]::Escape($key)+' = .*\r?$'
 if([regex]::Matches($text,$pattern).Count -gt 1){throw "Ambiguous option: $key"}
 if([regex]::IsMatch($text,$pattern)){$text=[regex]::Replace($text,$pattern,"$key = $value")}
 else{$heading='(?m)^\['+[regex]::Escape($section)+'\]\r?$';if(![regex]::IsMatch($text,$heading)){throw "Missing section: $section"};$text=[regex]::Replace($text,$heading,"[$section]`n$key = $value")}
}}
[IO.File]::WriteAllText($cfg,$text,[Text.UTF8Encoding]::new($false))
$lines=Get-ChildItem -LiteralPath $root -Recurse -File|Where-Object Name -ne 'SHA256SUMS.txt'|Sort-Object FullName|ForEach-Object {
 $relative=[IO.Path]::GetRelativePath($root,$_.FullName).Replace('\','/')
 '{0}  {1}' -f (Get-FileHash -LiteralPath $_.FullName).Hash,$relative
}
$lines|Set-Content -LiteralPath (Join-Path $root 'SHA256SUMS.txt') -Encoding utf8
'Dunan Ascension campaign profile generated separately. No installation or save changes.'
