$ErrorActionPreference = 'Continue'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Push-Location $repo
$out = & dotnet test MoralesLarios.OOFP.sln --nologo -v q 2>&1
Pop-Location
$logs = Join-Path $repo 'artifacts\logs'
New-Item -ItemType Directory -Force -Path $logs | Out-Null
$log = Join-Path $logs '_tests.log'
[System.IO.File]::WriteAllLines($log, ($out | ForEach-Object { [string]$_ }))
$res = $out | Where-Object { $_ -match 'Correctas!|Con error!|Superado:|Omitido:|Total:|error CS|Error\b' } | ForEach-Object { ([string]$_).Trim() }
$sum = Join-Path $logs '_tests_sum.log'
[System.IO.File]::WriteAllLines($sum, ($res | ForEach-Object { [string]$_ }))
Write-Output ('lineas resumen = ' + $res.Count)
