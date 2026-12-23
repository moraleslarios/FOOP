$ErrorActionPreference = 'Continue'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Push-Location $repo
$out = & dotnet build MoralesLarios.OOFP.sln -v q --nologo 2>&1
Pop-Location
$logs = Join-Path $repo 'artifacts\logs'
New-Item -ItemType Directory -Force -Path $logs | Out-Null
$log = Join-Path $logs '_build.log'
[System.IO.File]::WriteAllLines($log, ($out | ForEach-Object { [string]$_ }))
$errs = $out | Where-Object { $_ -match ': error ' } | ForEach-Object { [string]$_ } | Sort-Object -Unique
$warns = $out | Where-Object { $_ -match ': warning ' } | ForEach-Object { [string]$_ } | Sort-Object -Unique
$sum = Join-Path $logs '_build_sum.log'
$lines = @()
$lines += 'ERRORES UNICOS = ' + $errs.Count
$lines += $errs
$lines += 'ADVERTENCIAS UNICAS = ' + $warns.Count
$lines += $warns
[System.IO.File]::WriteAllLines($sum, ($lines | ForEach-Object { [string]$_ }))
Write-Output ('errores=' + $errs.Count + ' advertencias=' + $warns.Count)
