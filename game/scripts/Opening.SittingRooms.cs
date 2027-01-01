#nullable enable
using System;
using Godot;
using ManiacMansionReimagined.Core.Rooms;
using ManiacMansionReimagined.Rooms;

namespace ManiacMansionReimagined;

public partial class Opening
{
    private bool _libraryTorchOn;

    private bool LibraryTorchOn
    {
        get
        {
            if (_kitchenState.FlashlightOn)
                for (int i = 0; i < _party.Count; i++)
                    if (_library.IsAncestorOf(_party[i]) && _kitchenState.HasItem(i, "flashlight"))
                        return true;
            return false;
        }
    }

    private void ReactToChandelier()
    {
        // Cast is in character-ID order. The three party slots reflect selection order.
        foreach (var character in Cast)
        {
            int slot = _team.IndexOf(character);
            if (slot < 0 || !_lounge.IsAncestorOf(_party[slot])) continue;
            var feet = _party[slot].Position;
            if (feet.X is < 580 or > 915 || feet.Y is < 620 or > 985) continue;
            Say(_party[slot], TextFor("lounge.closeCall"));
            break;
        }
    }

    private bool ChooseLocalProp(YardDetails target, string verb, Action<string> reply)
    {
        if (verb == "inspect") return false;
        var state = _loungeState;
        var actor = _party[_active];
        string? item = _selectedItem;
        if (verb is "use" or "repair") _selectedItem = null;

        // Resolve refusals and successful mutations together, at the end of the approach.
        void AtContact(Func<string> outcome)
        {
            string line = "noEffect";
            ReachProp(target, () => { line = outcome(); return true; }, RefreshLounge, reply, result: () => line);
        }

        switch (target.Id)
        {
            case "radio":
                AtContact(() =>
                {
                    switch (verb)
                    {
                        case "open":
                            state.OpenRadio();
                            SyncRadio();
                            return state.TubeInstalled ? "tubeVisible" : "radioEmpty";
                        case "close":
                            state.CloseRadio();
                            return "radioLook";
                        case "turnOn":
                            state.SetRadioPower(true);
                            SyncRadio();
                            return state.RadioOn ? "radioPlaying" : "radioMissingTube";
                        case "turnOff":
                            state.SetRadioPower(false);
                            SyncRadio();
                            return "radioOff";
                        case "use" when item != null:
                            if (item != LoungeState.Tube) return "wrongItem";
                            if (!state.RadioOpen) return "openRadioFirst";
                            return state.InstallTube(_active, item) ? "tubeInstalled" : "noEffect";
                        default:
                            state.CloseRadio();
                            if (!state.RadioOn) return "radioOff";
                            _signal.Play();
                            return "signalSent";
                    }
                });
                return true;
            case "tube":
                AtContact(() => state.TakeTube(_active, _team[_active]) ? "tubeTaken" : "tubeRefused");
                return true;
            case "lampLeft" or "lampRight":
                ReachProp(target, () =>
                {
                    if (target.Id == "lampLeft") state.LeftLampOn = verb == "turnOn";
                    else state.RightLampOn = verb == "turnOn";
                    return true;
                }, RefreshLounge, reply);
                return true;
            case "phone":
                AtContact(() =>
                {
                    if (verb == "repair" || item != null && verb == "use")
                        return state.RepairPhone(_active, _team[_active], item);
                    if (!state.PhoneRepaired) return "phoneBroken";
                    _dialTone.Play();
                    return "dialTone";
                });
                return true;
            case "libraryStairs" or "notice":
                WalkRoom(_library, target.Feet, () =>
                {
                    FaceTarget(actor, target.Contact.X);
                    reply(verb switch
                    {
                        "read" => _libraryLayer.IsIlluminated(target.Contact) ? "noticeRead" : "tooDark",
                        "climb" => "stairsClosed",
                        _ when target.Id == "notice" => item == LoungeState.Tools && state.HasItem(_active, LoungeState.Tools)
                            ? "noticeTools" : "noEffect",
                        _ => "stairsRepair"
                    });
                });
                return true;
            case "hangingKey":
                FaceTarget(actor, target.Contact.X);
                reply("keyOutOfReach");
                return true;
            case "couch":
                AtContact(() => "couchFixed");
                return true;
            default:
                return false;
        }
    }
}
