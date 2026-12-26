#requires -Version 7.4
param([switch]$Live)
$ErrorActionPreference = 'Stop'
$root = Join-Path $PSScriptRoot '../game/scripts'
Add-Type -Path @(
    "$root/Core/Dialogue/NpcDialogue.cs"
    "$root/Core/Dialogue/EdProfile.cs"
    "$root/Infrastructure/Dialogue/DialogueSlots.cs"
    "$root/Core/Rooms/YardMailbox.cs"
    "$root/Core/Rooms/YardEntrance.cs"
    "$root/Application/ChooseNpcReply.cs"
    "$root/Infrastructure/Dialogue/LocalNpcReplyModel.cs"
    "$PSScriptRoot/NpcDialogue.cs"
)
$json = Get-Content "$root/../data/dialogue/weird_ed.json" -Raw -Encoding utf8
$null = [DialogueScenarios]::Run($json).GetAwaiter().GetResult()
[DialogueScenarios]::Continuity($json)
foreach ($lang in 'fr','en') {
    $null = [DialogueScenarios]::Simulated($lang, $json).GetAwaiter().GetResult()
    if ($Live) {
        $null = [DialogueScenarios]::Live($lang, $json).GetAwaiter().GetResult()
    }
}
foreach ($fps in 30,60) {
    [DialogueScenarios]::Doorbell($json, $fps)
    Write-Host "OK Ed doorbell $fps fps"
}
