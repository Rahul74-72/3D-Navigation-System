$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$target = Join-Path $root 'UnityProject\Assets\Campus\Landscape\Peepal broad heart-shaped leaves.asset'
$archive = Join-Path $root 'SourceAssets\Peepal.asset.gz'
$expected = 'D753D6A2338FDFC6AA452FF43DA8E11E678685076C7B04F2051FD63EB4DB6151'
if ((Test-Path -LiteralPath $target) -and (Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash -eq $expected) {
    Write-Host 'Unity landscape asset is already restored.'
    exit 0
}
$temporary = "$target.restore-tmp"
try {
    $inputStream = [IO.File]::OpenRead($archive)
    try {
        $gzip = [IO.Compression.GZipStream]::new($inputStream, [IO.Compression.CompressionMode]::Decompress)
        try {
            $outputStream = [IO.File]::Create($temporary)
            try { $gzip.CopyTo($outputStream) } finally { $outputStream.Dispose() }
        } finally { $gzip.Dispose() }
    } finally { $inputStream.Dispose() }
    if ((Get-FileHash -LiteralPath $temporary -Algorithm SHA256).Hash -ne $expected) { throw 'Landscape asset checksum mismatch.' }
    Move-Item -LiteralPath $temporary -Destination $target -Force
    Write-Host 'Unity landscape asset restored. You can now open UnityProject.'
} finally {
    if (Test-Path -LiteralPath $temporary) { Remove-Item -LiteralPath $temporary -Force }
}
