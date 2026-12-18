# Local Windows integration test. Only three read-only inputs are copied from the game.
param(
    [Parameter(Mandatory)][string]$SetupPath,
    [Parameter(Mandatory)][string]$GamePath,
    [Parameter(Mandatory)][string]$TowerZip
)
$ErrorActionPreference = 'Stop'
if (!$env:WINDIR) { throw 'Run this test on Windows.' }
$assembly = [Reflection.Assembly]::LoadFile((Resolve-Path -LiteralPath $SetupPath).Path)
$game = 'Suikoden I and II HD Remaster'
$testRoot = Join-Path ([IO.Path]::GetTempPath()) ('ReforgedCheck-' + [guid]::NewGuid().ToString('N'))
$lib = Join-Path $testRoot 'Second Library'
$folder = Join-Path $lib "steamapps\common\$game"
$plugin = Join-Path $folder 'BepInEx\plugins\ReforgedNightmare\ReforgedNightmare.dll'
$profile = Join-Path $folder 'BepInEx\config\nightmare.suikoden2.reforged.cfg'
$ledger = Join-Path $folder 'BepInEx\NightmareRebalance\army-ledger.json'
function Assert-SetupCheck($condition,[string]$label) {
    if (!$condition) { throw "Failed: $label" }
    Write-Host "PASS $label"
}
function Assert-Refused([string]$archive,[string]$expected) {
    $why = ''
    try { [void]$job.Install($archive) } catch { $why = $_.Exception.GetBaseException().Message }
    Assert-SetupCheck ($why.Contains($expected)) "refused $expected"
}
try {
    [void][IO.Directory]::CreateDirectory((Join-Path $testRoot 'steamapps'))
    [void][IO.Directory]::CreateDirectory($folder)
    [IO.File]::WriteAllText("$testRoot\steamapps\libraryfolders.vdf", ('"path"   "' + $lib.Replace('\','\\') + '"'))
    $job = [Activator]::CreateInstance($assembly.GetType('ReforgedSetup.Setup'),[object[]]@([string]$folder,[Action[string]]{ param($line) Write-Host $line }))
    Assert-Refused '' 'build 20278991'
    foreach ($name in @("$game.exe",'GameAssembly.dll',"$($game)_Data\il2cpp_data\Metadata\global-metadata.dat")) {
        $to = Join-Path $folder $name
        [void][IO.Directory]::CreateDirectory((Split-Path $to -Parent))
        Copy-Item -LiteralPath (Join-Path $GamePath $name) -Destination $to
    }
    $steam = $assembly.GetType('ReforgedSetup.Steam')
    Assert-SetupCheck ($steam::FindLibrary($testRoot) -eq $folder) 'secondary library'
    [IO.File]::WriteAllText("$folder\winhttp.dll",'conflict')
    Assert-Refused '' 'winhttp.dll'
    Remove-Item -LiteralPath "$folder\winhttp.dll"
    Assert-Refused "$folder\GameAssembly.dll" 'S2Tower 0.9.0'
    [void][IO.Directory]::CreateDirectory((Split-Path $ledger -Parent))
    [IO.File]::WriteAllText($ledger,'sentinel')
    # A regular file in place of plugins triggers a late write error.
    [IO.File]::WriteAllText("$folder\BepInEx\plugins",'unrelated')
    $why = ''
    try { [void]$job.Install('') } catch { $why = $_.Exception.Message }
    if (!$why.Contains('rolled back')) { throw "Unexpected rollback result: $why" }
    Assert-SetupCheck (!(Test-Path $profile) -and !(Test-Path "$folder\winhttp.dll")) 'rollback'
    Remove-Item -LiteralPath "$folder\BepInEx\plugins"
    $result = $job.Install('')
    Assert-SetupCheck ($result.Contains('skipped') -and (Get-FileHash $plugin).Hash -eq '6F7A428BB11EA90985584000F76C59B2F94D267861EACA4DB250839A5BAF4D78') 'core install without tower'
    Assert-SetupCheck ((Get-ChildItem "$folder\BepInEx\config" -File -Recurse).Count -eq 23) 'Dunan settings'
    Copy-Item -LiteralPath $plugin -Destination "$folder\BepInEx\plugins\renamed.dll"
    Assert-Refused '' 'duplicate plugin'
    Remove-Item -LiteralPath "$folder\BepInEx\plugins\renamed.dll"
    [IO.File]::AppendAllText($profile,"# preserve")
    $personal = (Get-FileHash $profile).Hash
    Remove-Item -LiteralPath $plugin
    $result = $job.Install($TowerZip)
    Assert-SetupCheck ($result.Contains('S2Tower verified') -and (Test-Path $plugin) -and (Get-ChildItem "$folder\BepInEx\plugins\S2Tower" -Recurse -File).Count -eq 20) 'repair and add S2Tower'
    $result = $job.Install('')
    Assert-SetupCheck ($result.Contains('Already installed') -and $result.Contains('Kept existing settings')) 'repeat without changes'
    Assert-SetupCheck ((Get-FileHash $profile).Hash -eq $personal -and [IO.File]::ReadAllText($ledger) -eq 'sentinel') 'personal config and ledger preserved'
} finally {
    if ((Split-Path $testRoot -Leaf) -match '^ReforgedCheck-[a-f0-9]{32}$' -and (Split-Path $testRoot -Parent) -eq [IO.Path]::GetTempPath().TrimEnd('\')) {
        Remove-Item -LiteralPath $testRoot -Recurse -Force
    }
}
