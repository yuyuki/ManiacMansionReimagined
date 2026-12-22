#requires -Version 7.4
using namespace ManiacMansionReimagined.Animations
$ErrorActionPreference = 'Stop'
Add-Type -Path (Join-Path $PSScriptRoot '../game/scripts/Animations/ClipDefinition.cs')
function Assert-Scenario([bool]$Condition, [string]$Scenario) {
    if (-not $Condition) { throw "FAILED: $Scenario" }
    Write-Output "OK: $Scenario"
}
foreach ($id in 'bernard', 'dave', 'jeff', 'razor', 'dr_fred', 'nurse_edna', 'weird_ed', 'syd', 'wendy', 'sandy') {
    $profile = Get-Content (Join-Path $PSScriptRoot "../tools/sprite/profiles/$id.json") -Raw | ConvertFrom-Json
    $catalog = [ClipCatalog]::Profile($profile.rest, $profile.cycle)
    $durations = @{ idle = $profile.rest; walk = $profile.cycle }
    foreach ($clipId in 'idle', 'walk') {
        foreach ($direction in [Orientation]::Right, [Orientation]::Left) {
            $clip = $catalog.Find($clipId, $direction)
            Assert-Scenario ($catalog.Supports($clipId, $direction) -and $null -ne $clip `
                -and $clip.Id -ceq $clipId -and $clip.ResourceName -ceq $clipId `
                -and $clip.Orientation -eq $direction -and $clip.Loop `
                -and $clip.Mirror -eq ($direction -eq [Orientation]::Left)) "$id $clipId $direction capability and orientation"
            Assert-Scenario ([math]::Abs($clip.Duration - $durations[$clipId]) -lt 0.00001 `
                -and $clip.Anchors.ContainsKey('ground') `
                -and $clip.Anchors['ground'].X -eq 0 -and $clip.Anchors['ground'].Y -eq 0) "$id $clipId $direction duration and origin"
        }
        Assert-Scenario (-not $catalog.Supports($clipId, [Orientation]::Front) `
            -and -not $catalog.Supports($clipId, [Orientation]::Back)) "$id $clipId missing front and back capabilities"
    }
    Assert-Scenario (-not $catalog.Supports('action', [Orientation]::Right) `
        -and -not $catalog.Supports('action', [Orientation]::Left) `
        -and -not $catalog.Supports('action', [Orientation]::Front) `
        -and -not $catalog.Supports('action', [Orientation]::Back)) "$id missing action capabilities"
}
$rejected = $false
try { $null = [ClipCatalog]::Profile(0, 1) } catch { $rejected = $true }
Assert-Scenario $rejected 'Invalid idle duration rejected'
$rejected = $false
try { $null = [ClipCatalog]::Profile(3, -1) } catch { $rejected = $true }
Assert-Scenario $rejected 'Invalid walk duration rejected'

$first = [ClipCatalog]::Profile(3, 1)
$other = [ClipCatalog]::Profile(4, 2)
Assert-Scenario ($first.Find('idle', [Orientation]::Right).Duration -eq 3 `
    -and $first.Find('walk', [Orientation]::Right).Duration -eq 1 `
    -and $other.Find('idle', [Orientation]::Right).Duration -eq 4 `
    -and $other.Find('walk', [Orientation]::Right).Duration -eq 2) 'Independent profile catalogs'
