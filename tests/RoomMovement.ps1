#requires -Version 7.4
# Run in a new PowerShell process. Only the two pure C# files are compiled.
using namespace ManiacMansionReimagined.Core.Rooms
using namespace ManiacMansionReimagined.Application

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$game = Join-Path $PSScriptRoot '../game'
Add-Type -Path @(
    (Join-Path $game 'scripts/Core/Rooms/RoomCoordinateMapper.cs')
    (Join-Path $game 'scripts/Application/MoveCharacter.cs')
)

function Assert-Scenario([bool]$Condition, [string]$Scenario) {
    if (-not $Condition) { throw "FAILED: $Scenario" }
    Write-Output "OK: $Scenario"
}

# A 1000 x 500 room occupies x = [100, 1100) in this control.
$room = [RoomCoordinateMapper]::Fit(1200, 500, 1000, 500)
$actor = [MoveCharacter]::new(100, 100)
$other = [MoveCharacter]::new(750, 30)
Assert-Scenario ($actor.TrySetTarget($room, 700, 10) -and $actor.Target -eq 600) 'Click maps to room pixels'
Assert-Scenario (-not $actor.TrySetTarget($room, 99, 10) -and $actor.Target -eq 600) 'Letterbox click preserves target'
Assert-Scenario (-not $actor.TrySetTarget($room, 1100, 10)) 'Right edge is excluded'
Assert-Scenario (-not $actor.TrySetTarget($room, 300, 500)) 'Bottom edge is excluded'
$actor.Advance(2)
Assert-Scenario ($actor.Position -eq 300 -and $actor.IsMoving) 'Movement covers speed times elapsed time'
Assert-Scenario ($actor.TrySetTarget($room, 200, 400) -and $actor.Target -eq 100) 'A second click reverses the walk'

# With half scale and vertical bands the old position and target must both reproject.
$small = [RoomCoordinateMapper]::Fit(500, 450, 1000, 500)
Assert-Scenario ($small.ProjectX($actor.Position) -eq 150 -and $small.ProjectY(420) -eq 310) 'Resize reprojects the feet'
Assert-Scenario ($small.ProjectX($actor.Target) -eq 50) 'Resize preserves the destination'
Assert-Scenario (-not $actor.TrySetTarget($small, 200, 99) -and $actor.Target -eq 100) 'Top band is ignored'
$actor.Advance(10)
Assert-Scenario ($actor.Position -eq 100 -and -not $actor.IsMoving) 'Last step stops exactly at the newer target'
Assert-Scenario ($actor.TrySetTarget($small, 50, 120) -and -not $actor.IsMoving) 'Clicking current position keeps idle'
Assert-Scenario ($actor.TrySetTarget($small, 0, 150) -and $actor.Target -eq 24) 'Left margin'
Assert-Scenario ($actor.TrySetTarget($small, 499, 150) -and $actor.Target -eq 976) 'Right margin'
$empty = [RoomCoordinateMapper]::Fit(0, 0, 1000, 500)
Assert-Scenario (-not $actor.TrySetTarget($empty, 0, 0) -and $actor.Target -eq 976) 'Zero-size view rejects clicks'
Assert-Scenario ($other.Position -eq 750 -and -not $other.IsMoving) 'Moving one actor leaves the other idle'
Assert-Scenario ($other.TrySetTarget($room, 300, 40)) 'Second actor accepts its own target'
$other.Advance(2)
Assert-Scenario ($other.Position -eq 690 -and $actor.Position -eq 100 -and $actor.Target -eq 976) 'Speeds and targets are independent'

function Get-MissingResources([string]$SceneText) {
    foreach ($match in [regex]::Matches($SceneText, 'path="res://([^"]+)"')) {
        $path = $match.Groups[1].Value
        if (-not (Test-Path -LiteralPath (Join-Path $game $path) -PathType Leaf)) { $path }
    }
}

$scene = Get-Content -LiteralPath (Join-Path $game 'scenes/main.tscn') -Raw
$missing = @(Get-MissingResources $scene)
Assert-Scenario ($missing.Count -eq 0) "Scene resources exist (missing: $($missing -join ', '))"
$invalid = $scene.Replace('assets/rooms/room_07.png', 'assets/rooms/__missing_room__.png')
$missing = @(Get-MissingResources $invalid)
Assert-Scenario ($missing.Count -eq 1 -and $missing[0] -eq 'assets/rooms/__missing_room__.png') 'Missing room is detected in an in-memory scene copy'

$keys = @{}
foreach ($language in 'fr', 'en') {
    $rows = @(Import-Csv -LiteralPath (Join-Path $game "localization/$language.csv"))
    $keys[$language] = @($rows.key | Sort-Object -CaseSensitive -Unique)
    $emptyRows = @($rows | Where-Object { -not $_.key.Trim() -or -not $_.text.Trim() })
    Assert-Scenario ($rows.Count -gt 0 -and $rows.Count -eq $keys[$language].Count -and $emptyRows.Count -eq 0) "$language keys are unique and populated"
}
$differences = @(Compare-Object $keys.fr $keys.en -CaseSensitive)
Assert-Scenario ($differences.Count -eq 0) 'FR and EN contain the same keys'
$prototype = Get-Content -LiteralPath (Join-Path $game 'data/rooms/prototype_room.json') -Raw | ConvertFrom-Json
foreach ($key in @($prototype.name_key) + @($prototype.interactions.response_key)) {
    Assert-Scenario ($keys.fr -ccontains $key) "Prototype key $key is translated"
}
