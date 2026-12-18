#requires -Version 7.0
# Windows maintainer build. Never publish the output automatically.
param(
    [Parameter(Mandatory)][string]$PluginPath,
    [Parameter(Mandatory)][string]$LoaderZip,
    [Parameter(Mandatory)][string]$TowerZip,
    [Parameter(Mandatory)][string]$OutputDirectory
)
$ErrorActionPreference = 'Stop'
$root = (Get-Item "$PSScriptRoot/..").FullName
$output = [IO.Path]::GetFullPath($OutputDirectory)
if (($output + '\').StartsWith($root + '\',[StringComparison]::OrdinalIgnoreCase)) { throw 'Choose an output directory outside the repository.' }
$exe = Join-Path $output 'Reforged-Nightmare-10.0-Setup.exe'
if (Test-Path -LiteralPath $exe) { throw 'Use a fresh destination to preserve the previous installer.' }
$compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
function Assert-SetupInput($file, $expected) {
    if ((Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash -ne $expected) { throw "Unexpected SHA256 for $file" }
}

Assert-SetupInput $PluginPath '6F7A428BB11EA90985584000F76C59B2F94D267861EACA4DB250839A5BAF4D78'
Assert-SetupInput $LoaderZip '616EC7EB06CF11B2A0000E8FCEF04D1B12BB58E84A2E0BDAC9523234FC193CEB'
Assert-SetupInput $TowerZip '48C36C9712560AFCE28558086549F2462121782FF236A09F84B87A47B7F155FF'
$temp = Join-Path ([IO.Path]::GetTempPath()) ('ReforgedSetup-' + [guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($temp)
try {
    $profile = Join-Path $temp 'profile'
    & "$PSScriptRoot/prepare-dunan-ascension.ps1" -OutputDirectory $profile
    $sums = Join-Path $profile 'SHA256SUMS.txt'
    Assert-SetupInput $sums 'B0AE5599BF35D38F726DAA83A4B1E2A2AB5B88DFD7ED0E20266A86D9C86EE006'
    $inventory = [Collections.Generic.List[string]]::new()
    $resources = [Collections.Generic.List[string]]::new()
    function Add-SetupResource($file, $relative) {
        $hash = (Get-FileHash -LiteralPath $file).Hash
        $inventory.Add("mod $hash $relative")
        $resources.Add("/resource:$file,$relative")
    }
    foreach ($line in Get-Content -LiteralPath $sums) {
        $hash,$relative = $line -split '  ',2
        $file = Join-Path $profile $relative
        Assert-SetupInput $file $hash
        Add-SetupResource $file $relative
    }
    $folder = 'BepInEx/plugins/ReforgedNightmare'
    Add-SetupResource (Resolve-Path -LiteralPath $PluginPath).Path "$folder/ReforgedNightmare.dll"
    foreach ($name in @('LICENSE','THIRD_PARTY_NOTICES.md',
        'licenses/BepInEx-LGPL-2.1.txt','licenses/HarmonyX-MIT.txt',
        'licenses/Il2CppInterop-LGPL-3.0.txt','licenses/PKCore-MIT.txt',
        'licenses/S2-Character-Mod-MIT.txt','licenses/Suikoden-Fix-MIT.txt')) {
        Add-SetupResource "$root/$name" "$folder/$name"
    }
    # Dependencies contribute only names and hashes. Never embed either archive.
    foreach ($kind in 'loader','tower') {
        $zip = [IO.Compression.ZipFile]::OpenRead($(if ($kind -eq 'loader') { $LoaderZip } else { $TowerZip }))
        try {
            foreach ($entry in $zip.Entries) {
                if (!$entry.Name) { continue }
                $stream = $entry.Open()
                try { $hash = (Get-FileHash -InputStream $stream).Hash } finally { $stream.Dispose() }
                $inventory.Add("$kind $hash $($entry.FullName)")
            }
        } finally { $zip.Dispose() }
    }
    $inventory | Set-Content -LiteralPath "$temp/files.txt" -Encoding ascii
    [void][IO.Directory]::CreateDirectory($output)
    & $compiler /nologo /target:winexe /platform:x64 /optimize+ /debug- /warnaserror+ /codepage:65001 "/out:$exe" "/win32manifest:$PSScriptRoot\installer\app.manifest" /r:System.IO.Compression.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "/resource:$temp/files.txt,files" @resources "$PSScriptRoot\installer\Setup.cs" "$PSScriptRoot\installer\Window.cs"
    if ($LASTEXITCODE) { throw 'Windows setup compilation failed.' }
    $hash = (Get-FileHash -LiteralPath $exe).Hash
    "$hash  $([IO.Path]::GetFileName($exe))" | Set-Content -LiteralPath "$exe.sha256" -Encoding ascii
    Write-Output "Built $exe ($hash)"
} finally {
    if ((Split-Path $temp -Leaf) -match '^ReforgedSetup-[a-f0-9]{32}$' -and (Split-Path $temp -Parent) -eq [IO.Path]::GetTempPath().TrimEnd('\')) {
        Remove-Item -LiteralPath $temp -Recurse -Force
    }
}
