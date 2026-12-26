$ErrorActionPreference = 'Stop'
$edge = "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe"
$profile = Join-Path $env:TEMP "ed-art"
$source = [uri](Resolve-Path "$PSScriptRoot/art.html").Path
$target = New-Item -ItemType Directory -Force "$PSScriptRoot/../../game/assets/rooms/ed"
$dom = & $edge --headless --disable-gpu --no-first-run --disable-background-networking --allow-file-access-from-files "--user-data-dir=$profile" --dump-dom $source.AbsoluteUri 2>$null | Out-String
$images = [regex]::Matches(($dom -join "`n"), '<pre>(board|room_26|door_26|room_38|room_12|room_13|room_11|room_10) ([A-Za-z0-9+/=]+)</pre>')
if ($images.Count -ne 8) { throw "Rendu incomplet ($($images.Count)/8)" }
foreach ($image in $images) {
    $name = $image.Groups[1].Value
    $folder = if ($name -eq 'board') { $PSScriptRoot } else { $target.FullName }
    [IO.File]::WriteAllBytes((Join-Path $folder "$name.png"), [Convert]::FromBase64String($image.Groups[2].Value))
}
