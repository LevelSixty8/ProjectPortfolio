$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$solutions = @(
    'soap/Q1_Q2_SOAP_WinForms.sln',
    'soap/Q3_Q4_SelfHost_Console.sln',
    'rest-mvc/CypherRestService.sln',
    'xml-messaging/CSE446Assignment3_Q5.sln'
)
foreach ($relative in $solutions) {
    $solution = Join-Path $root $relative
    Push-Location (Split-Path $solution)
    try {
        & nuget restore $solution -NonInteractive -Source 'https://api.nuget.org/v3/index.json'
        if ($LASTEXITCODE -ne 0) { throw "NuGet restore failed: $relative" }
        $packages = Join-Path (Split-Path $solution) 'packages'
        foreach ($manifest in Get-ChildItem -Path (Split-Path $solution) -Filter frontend-assets.json -Recurse -File | Where-Object { $_.FullName -notlike "$packages*" }) {
            $assets = Get-Content -LiteralPath $manifest.FullName -Raw | ConvertFrom-Json
            foreach ($asset in $assets.PSObject.Properties) {
                $source = Join-Path $packages $asset.Value
                if (-not (Test-Path -LiteralPath $source -PathType Leaf)) { throw "Missing dependency asset: $($asset.Value)" }
                $destination = Join-Path $manifest.DirectoryName $asset.Name
                New-Item -Path (Split-Path $destination) -ItemType Directory -Force | Out-Null
                Copy-Item -LiteralPath $source -Destination $destination -Force
            }
        }
        & msbuild $solution /m /t:Build /p:Configuration=Release /p:Platform="Any CPU" /v:minimal
        if ($LASTEXITCODE -ne 0) { throw "Build failed: $relative" }
    } finally {
        Pop-Location
    }
}
