param([Parameter(Mandatory=$true)][string]$Source)
$ErrorActionPreference = 'Stop'
$root = Get-Item -LiteralPath $Source
if (-not $root.PSIsContainer) { $root = $root.Directory }
if ($root.Name -match '^202[4-7]$') { $root = $root.Parent }
if ($root.Name -eq 'Sinotech') { $root = $root.Parent }
$template = Join-Path $PSScriptRoot 'Sinotech_Setup.vdproj'
$output = Join-Path $PSScriptRoot 'Sinotech_Files.vdproj'
$text = [IO.File]::ReadAllText($template)
if ($text -notmatch '"Hierarchy"\s*\{\s*\}' -or $text -notmatch '"File"\s*\{\s*\}' -or $text -notmatch '"Property" = "8:TARGETDIR"\s*"Folders"\s*\{\s*\}') {
    throw 'Use the empty Sinotech_Setup template. Existing project entries were found.'
}
$entries = [Text.StringBuilder]::new()
$files = [Text.StringBuilder]::new()
function New-SetupKey { '_' + [guid]::NewGuid().ToString('N').ToUpperInvariant() }
function Get-SetupFolder([string]$relative, [int]$indent) {
    $folderKey = New-SetupKey
    $name = Split-Path $relative -Leaf
    $children = ''
    if ($relative -eq 'Sinotech') {
        $children = (Get-SetupFolder 'Sinotech\2024' 20) + (Get-SetupFolder 'Sinotech\2025' 20)
    } else {
        $dir = Join-Path $root.FullName $relative
        $filter = if ($relative -like 'Sinotech\*') { '*.dll' } else { 'Sinotech.addin' }
        $items = @(Get-ChildItem -LiteralPath $dir -File -Filter $filter)
        $required = if ($relative -eq 'Sinotech\2024') { 'Sinotech.dll' } elseif ($relative -eq 'Sinotech\2025') { 'Sinotech_2025.dll' } else { 'Sinotech.addin' }
        if ($items.Name -notcontains $required) { throw "Missing $dir\$required" }
        if ($relative -like 'Sinotech\*') {
            if ($relative -eq 'Sinotech\2024' -and $items.Name -notcontains 'System.Memory.dll') {
                throw "Missing $dir\System.Memory.dll"
            }
            foreach ($suffix in '', '.Core', '.Fonts', '.Tokenization', '.Tokens') {
                if ($items.Name -notcontains "UglyToad.PdfPig$suffix.dll") { throw "Missing PdfPig$suffix in $dir" }
            }
        }
        foreach ($item in $items) {
            $key = New-SetupKey
            $path = $item.FullName.Replace('\','\\')
            [void]$entries.AppendLine(@"
        "Entry"
        {
        "MsmKey" = "8:$key"
        "OwnerKey" = "8:_UNDEFINED"
        "MsmSig" = "8:_UNDEFINED"
        }
"@)
            [void]$files.AppendLine(@"
            "{1FB2D0AE-D3B9-43D4-B9DD-F88EC61E35DE}:$key"
            {
            "SourcePath" = "8:$path"
            "TargetName" = "8:$($item.Name)"
            "Tag" = "8:"
            "Folder" = "8:$folderKey"
            "Condition" = "8:"
            "Transitive" = "11:FALSE"
            "Vital" = "11:TRUE"
            "ReadOnly" = "11:FALSE"
            "Hidden" = "11:FALSE"
            "System" = "11:FALSE"
            "Permanent" = "11:FALSE"
            "SharedLegacy" = "11:FALSE"
            "PackageAs" = "3:1"
            "Register" = "3:1"
            "Exclude" = "11:FALSE"
            "IsDependency" = "11:FALSE"
            "IsolateTo" = "8:"
            }
"@)
        }
    }
    $pad = ' ' * $indent
    $property = New-SetupKey
    return @"
$pad"{9EF0B969-E518-4E46-987F-47570745A589}:$folderKey"
$pad{
$pad"Name" = "8:$name"
$pad"AlwaysCreate" = "11:FALSE"
$pad"Condition" = "8:"
$pad"Transitive" = "11:FALSE"
$pad"Property" = "8:$property"
$pad    "Folders"
$pad    {
$children$pad    }
$pad}
"@ + [Environment]::NewLine
}
$folders = foreach ($relative in '2024','2025','2026','2027','Sinotech') { Get-SetupFolder $relative 16 }
$text = $text -replace '("Hierarchy"\s*\{\r?\n)', ('$1' + $entries.ToString())
$text = $text -replace '("File"\s*\{\r?\n)', ('$1' + $files.ToString().Replace('$','$$'))
$text = $text -replace '("Property" = "8:TARGETDIR"\s*"Folders"\s*\{\r?\n)', ('$1' + ($folders -join ''))
$text = $text.Replace('"ProjectName" = "8:Sinotech_Setup"', '"ProjectName" = "8:Sinotech_Files"')
$text = $text -replace '"PackageCode" = "8:\{[^}]+\}"', ('"PackageCode" = "8:{' + [guid]::NewGuid().ToString().ToUpperInvariant() + '}"')
$text = $text.Replace('Debug\\Sinotech_Setup.msi','FilesDebug\\Sinotech_Setup.msi').Replace('Release\\Sinotech_Setup.msi','FilesRelease\\Sinotech_Setup.msi')
[IO.File]::WriteAllText($output, ($text -replace '\r?\n',"`r`n"), [Text.UTF8Encoding]::new($true))
Write-Host "Generated $output"



