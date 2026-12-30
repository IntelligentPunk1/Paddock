param(
    [Parameter(Mandatory)]
    [string] $PublishDirectory,

    [Parameter(Mandatory)]
    [ValidatePattern('^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\z')]
    [string] $Version
)

$ErrorActionPreference = 'Stop'
$exe = Get-Item -LiteralPath (Join-Path $PublishDirectory 'Paddock.exe')
$publishedLicense = Join-Path $PublishDirectory 'LICENSE'
$sourceLicense = Join-Path $PSScriptRoot '../LICENSE'

if ((Get-FileHash -LiteralPath $publishedLicense).Hash -ne (Get-FileHash -LiteralPath $sourceLicense).Hash) {
    throw 'The published LICENSE differs from the source LICENSE.'
}

$info = $exe.VersionInfo
if ($info.ProductName -ne 'Paddock Punk Edition' -or
    $info.FileDescription -ne 'Paddock Punk Edition' -or
    $info.CompanyName -ne 'Intelligent Punk Prod.' -or
    $info.FileVersion -ne $Version -or
    $info.ProductVersion -ne $Version -or
    $info.LegalCopyright -notlike '*Copyright (c) 2026 Paddock Contributors*') {
    throw 'Unexpected Paddock.exe version metadata.'
}

# Latin-1 decodes bytes one-to-one, including arbitrary bytes in the uncompressed bundle.
$encoding = [Text.Encoding]::Latin1
$licenseBytes = [IO.File]::ReadAllBytes($publishedLicense)
$bundle = $encoding.GetString([IO.File]::ReadAllBytes($exe.FullName))
if (-not $bundle.Contains($encoding.GetString($licenseBytes), [StringComparison]::Ordinal)) {
    throw 'Paddock.exe does not contain the full published LICENSE.'
}
