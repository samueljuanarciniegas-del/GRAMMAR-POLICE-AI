param(
    [Parameter(Mandatory = $true, Position = 0)]
    [string]$DllPath,
    [Parameter(Position = 1)]
    [string]$OutputPath = ".\PolicingRedefined-API.txt"
)

$resolved = (Resolve-Path -LiteralPath $DllPath).Path
$assembly = [System.Reflection.Assembly]::LoadFrom($resolved)
$lines = New-Object System.Collections.Generic.List[string]
$lines.Add("Assembly: $($assembly.FullName)")
$lines.Add("File: $resolved")
$lines.Add("")

try {
    $types = $assembly.GetExportedTypes()
}
catch [System.Reflection.ReflectionTypeLoadException] {
    $types = $_.Exception.Types | Where-Object { $_ -ne $null -and $_.IsPublic }
}

foreach ($type in ($types | Where-Object {
    $_.FullName -match 'PolicingRedefined\.API' -or $_.Name -match 'API$'
} | Sort-Object FullName)) {
    $lines.Add("TYPE: $($type.FullName)")
    $flags = [System.Reflection.BindingFlags]::Public -bor [System.Reflection.BindingFlags]::Static -bor [System.Reflection.BindingFlags]::Instance -bor [System.Reflection.BindingFlags]::DeclaredOnly
    foreach ($method in ($type.GetMethods($flags) | Sort-Object Name)) {
        $parameters = @($method.GetParameters() | ForEach-Object {
            "$($_.ParameterType.FullName) $($_.Name)"
        }) -join ", "
        $staticLabel = ""
        if ($method.IsStatic) { $staticLabel = "static " }
        $lines.Add("  $staticLabel$($method.ReturnType.FullName) $($method.Name)($parameters)")
    }
    foreach ($property in ($type.GetProperties($flags) | Sort-Object Name)) {
        $lines.Add("  PROPERTY $($property.PropertyType.FullName) $($property.Name)")
    }
    $lines.Add("")
}

$lines | Set-Content -LiteralPath $OutputPath -Encoding UTF8
Write-Host "API report saved to: $((Resolve-Path $OutputPath).Path)"
