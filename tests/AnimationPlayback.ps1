#requires -Version 7.4
using namespace ManiacMansionReimagined.Animations
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
Add-Type -Path @(
    (Join-Path $PSScriptRoot '../game/scripts/Animations/ClipDefinition.cs')
    (Join-Path $PSScriptRoot '../game/scripts/Animations/ClipPlayback.cs')
)

function Assert-Scenario([bool]$Condition, [string]$Scenario) {
    if (-not $Condition) { throw "FAILED: $Scenario" }
    Write-Output "OK: $Scenario"
}

$profile = [ClipCatalog]::Profile(3, 1)
$clips = [System.Collections.Generic.List[ClipDefinition]]::new()
foreach ($orientation in [Orientation]::Right, [Orientation]::Left) {
    foreach ($id in 'idle', 'walk') { $clips.Add($profile.Find($id, $orientation)) }
}
foreach ($id in 'action', 'cinematic', 'terminal') {
    $clips.Add([ClipDefinition]::new($id, [Orientation]::Right, $id, 1, $false, $false, [ClipFallback]::Refuse, $null, $null))
}
$catalog = [ClipCatalog]::new($clips)
$actor = [ClipPlayback]::new($catalog, [Orientation]::Right, $null)
$other = [ClipPlayback]::new($catalog, [Orientation]::Left, $null)
$right = [Orientation]::Right
$left = [Orientation]::Left
$refuse = [ClipFallback]::Refuse

Assert-Scenario ($actor.Current.Id -ceq 'idle' -and $actor.Current.Orientation -eq $right -and $actor.Priority -eq [AnimationPriority]::Idle) 'Initial idle'
Assert-Scenario ($actor.Request('walk', $right, [AnimationPriority]::Walk, $refuse) -eq [ClipRequestResult]::Played) 'Request walk'
$previous = $actor.Current
$null = $actor.Request('walk', $right, [AnimationPriority]::Walk, $refuse)
Assert-Scenario (-not [ClipPlayback]::RequiresRestart($previous, $actor.Current)) 'Repeated walk retains phase'
$null = $actor.Request('walk', $left, [AnimationPriority]::Walk, $refuse)
Assert-Scenario ($actor.Current.Mirror -and $actor.Current.Orientation -eq $left -and -not [ClipPlayback]::RequiresRestart($previous, $actor.Current)) 'Direction change retains phase'
Assert-Scenario ($other.Current.Id -ceq 'idle' -and $other.Current.Orientation -eq $left -and $other.Priority -eq [AnimationPriority]::Idle) 'Shared catalog has isolated playback state'
Assert-Scenario ($actor.Request('absent', $right, [AnimationPriority]::Action, $refuse) -eq [ClipRequestResult]::Unavailable -and $actor.Current.Id -ceq 'walk' -and $actor.Current.Orientation -eq $left -and $actor.Priority -eq [AnimationPriority]::Walk) 'Required missing clip refuses without mutation'
Assert-Scenario ($actor.Request('absent', [Orientation]::Front, [AnimationPriority]::Action, [ClipFallback]::SafeIdle) -eq [ClipRequestResult]::SafeIdle -and $actor.Current.Id -ceq 'idle' -and $actor.Current.Orientation -eq $left -and $actor.Priority -eq [AnimationPriority]::Idle) 'Optional missing clip returns to stable idle'

$null = $actor.Request('walk', $left, [AnimationPriority]::Walk, $refuse)
$previous = $actor.Current
Assert-Scenario ($actor.Request('action', $right, [AnimationPriority]::Action, $refuse) -eq [ClipRequestResult]::Played -and [ClipPlayback]::RequiresRestart($previous, $actor.Current) -and $actor.Current.Orientation -eq $right) 'Action interrupts walk and changes orientation'
Assert-Scenario ($actor.Request('walk', $right, [AnimationPriority]::Walk, $refuse) -eq [ClipRequestResult]::BlockedByPriority -and $actor.Current.Id -ceq 'action') 'Walk cannot interrupt action'
Assert-Scenario (-not $actor.Complete('unrelated') -and $actor.Current.Id -ceq 'action') 'Unrelated finish ignored'
Assert-Scenario ($actor.Request('absent', $right, [AnimationPriority]::Walk, [ClipFallback]::SafeIdle) -eq [ClipRequestResult]::BlockedByPriority -and $actor.Current.Id -ceq 'action') 'Low-priority fallback cannot interrupt action'
Assert-Scenario ($actor.Request('cinematic', $right, [AnimationPriority]::Cinematic, $refuse) -eq [ClipRequestResult]::Played -and $actor.Current.Id -ceq 'cinematic') 'Cinematic interrupts action'
Assert-Scenario ($actor.Request('action', $right, [AnimationPriority]::Action, $refuse) -eq [ClipRequestResult]::BlockedByPriority -and $actor.Current.Id -ceq 'cinematic') 'Action cannot interrupt cinematic'
Assert-Scenario ($actor.Request('terminal', $right, [AnimationPriority]::Terminal, $refuse) -eq [ClipRequestResult]::Played -and $actor.Current.Id -ceq 'terminal') 'Terminal interrupts cinematic'
Assert-Scenario ($actor.Request('cinematic', $right, [AnimationPriority]::Cinematic, $refuse) -eq [ClipRequestResult]::BlockedByPriority -and $actor.Current.Id -ceq 'terminal') 'Cinematic cannot interrupt terminal'
$actor.Cancel()
Assert-Scenario ($actor.Current.Id -ceq 'idle' -and $actor.Current.Orientation -eq $left -and $actor.Priority -eq [AnimationPriority]::Idle) 'Cancel restores idle and stable orientation'
Assert-Scenario (-not $actor.Complete('terminal') -and -not $actor.Complete('idle')) 'Stale finish and looping idle ignored'
$null = $actor.Request('action', $right, [AnimationPriority]::Action, $refuse)
Assert-Scenario ($actor.Complete('action') -and $actor.Current.Id -ceq 'idle' -and $actor.Current.Orientation -eq $left -and $actor.Priority -eq [AnimationPriority]::Idle) 'Non-looping clip finishes once and restores idle'
Assert-Scenario (-not $actor.Complete('action') -and $other.Current.Id -ceq 'idle' -and $other.Current.Orientation -eq $left) 'Repeated finish ignored and second actor unaffected'
