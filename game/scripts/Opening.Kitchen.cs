#nullable enable
using System.Linq;
using Godot;
using ManiacMansionReimagined.Characters;
using Orientation = ManiacMansionReimagined.Animations.Orientation;
using ManiacMansionReimagined.Animations;
using ManiacMansionReimagined.Core.Rooms;
using ManiacMansionReimagined.Rooms;

namespace ManiacMansionReimagined;

public partial class Opening
{
    private string? _selectedItem;
    private YardDetails? _pendingUse;

    private string[] KitchenChoices(string target)
    {
        string[] choices = target == "kitchenDoor"
            ? _hallState.Kitchen ? ["enter", "close", "inspect"] : ["open", "inspect"]
            : _kitchenState.Choices(target, _active).ToArray();
        if (_selectedItem != null && target is not ("kitchenDoor" or "diningDoor" or "blood" or "window" or "knives" or "stove" or "chainsaw"))
            choices = ["use", .. choices.Where(verb => verb != "use")];
        return choices;
    }

    private string KitchenDefault(string target) => KitchenChoices(target).FirstOrDefault() ?? "inspect";

    private void SelectItem(string item)
    {
        if (item == "badge" && !_pendingUse.HasValue)
        {
            _modal.Hide();
            _selectedItem = null;
            Say(_party[_active], TextFor("dungeon.badgeRead"));
            return;
        }
        if (_pendingUse is { } target)
        {
            _modal.Hide();
            ChooseKitchen(target, "use", item);
            return;
        }

        bool transferable = item is "flashlight" or "hamster" or "cheese" or "lettuce" or "bottles" or "pepsi";
        int[] recipients = transferable ? Enumerable.Range(0, PartySize)
            .Where(i => i != _active && CurrentRoom.IsAncestorOf(_party[i])).ToArray() : [];
        if (item is "flashlight" or "chainsaw" or "envelope" || recipients.Length > 0)
        {
            string[] verbs = item switch
            {
                "flashlight" or "chainsaw" => _kitchenState.Choices(item, _active).ToArray(),
                "envelope" => ["use", "open"],
                _ => ["use"]
            };
            if (recipients.Length > 0) verbs = [.. verbs, "give"];
            _selectedItem = null;
            _wheelCenter = GetLocalMousePosition();
            ResetWheel();
            for (int i = 0; i < verbs.Length; i++)
            {
                string verb = verbs[i];
                AddSector(verb, i, verbs.Length, TextFor($"yard.{verb}"), () =>
                {
                    if (verb == "give")
                    {
                        ResetWheel();
                        for (int j = 0; j < recipients.Length; j++)
                        {
                            int slot = recipients[j];
                            string id = _team[slot];
                            AddSector(id, j, recipients.Length, TextFor(id), () =>
                            {
                                _modal.Hide();
                                if (_kitchenState.Give(_active, slot, item))
                                    Say(_party[_active], string.Format(TextFor("kitchen.given"), TextFor(id)));
                            }, GD.Load<Texture2D>($"res://assets/sprites/{id}/parts/head.png"));
                        }
                        return;
                    }
                    _modal.Hide();
                    CancelCommand();
                    if (item == "envelope" && verb == "open")
                    {
                        Say(_party[_active], TextFor($"kitchen.{_kitchenState.OpenEnvelope(_active)}"));
                        return;
                    }
                    if (verb == "use" && item is not ("flashlight" or "chainsaw"))
                    {
                        SelectForUse(item);
                        return;
                    }
                    ChooseKitchen(new YardDetails(item, _party[_active].Position), verb);
                });
            }
            return;
        }
        SelectForUse(item);
    }

    private string InventoryText(string key) => TextFor(key switch
    {
        "kitchen.item.cassette" => "lounge.item.cassette",
        "kitchen.item.rusty_key" => "lounge.item.rustyKey",
        "kitchen.item.badge" => "dungeon.item.badge",
        "kitchen.item.key" or "kitchen.item.letter" or "kitchen.item.stamps" or "kitchen.item.parcel" => "yard." + key[13..],
        "kitchen.item.envelope" when _kitchenState.EnvelopeTorn => "kitchen.item.tornEnvelope",
        _ => key
    });

    private void SelectForUse(string item)
    {
        _selectedItem = item;
        _modal.Hide();
        Say(_party[_active], TextFor("kitchen.itemSelected").Replace("{item}", InventoryText($"kitchen.item.{item}")));
    }

    private void ChooseKitchen(YardDetails target, string verb, string? item = null)
    {
        if (verb == "use" && target.Id is not ("stove" or "chainsaw"))
        {
            item ??= _selectedItem;
            _selectedItem = null;
            if (item == null)
            {
                _pendingUse = target;
                ShowInventory();
                return;
            }
        }

        if (verb == "inspect")
        {
            FaceTarget(_party[_active], target.Contact.X);
            string key = target.Id == "kitchenDoor" && !_hallState.Kitchen
                ? "kitchenDoorClosedLook"
                : target.Id == "kitchenDoor" ? "kitchenDoorOpenLook"
                : _kitchenState.Look(target.Id);
            Say(_party[_active], TextFor($"kitchen.{key}"));
            return;
        }

        void Act()
        {
            if (verb == "enter" && target.Id == "kitchenDoor")
            {
                CrossKitchenDoor(false);
                return;
            }

            if (target.Id == "kitchenDoor")
            {
                _hallState = _hallState with { Kitchen = verb == "open" };
                RefreshHall();
                Say(_party[_active], TextFor(verb == "open" ? "kitchen.doorOpen" : "kitchen.doorClose"));
                return;
            }

            if (target.Id == "chainsaw" && verb is "use" or "turnOn")
            {
                Say(_party[_active], TextFor(_team[_active] == "syd" ? "kitchen.sydGas" : "kitchen.chainsawGas"));
                return;
            }
            if (verb == "use")
            {
                if (item == null)
                {
                    string message = _kitchenState.Refusal(target.Id, verb, _active) ?? "selectItem";
                    Say(_party[_active], TextFor($"kitchen.{message}"));
                    return;
                }
                string? result = _kitchenState.Use(target.Id, item, _active, _team[_active]);
                if (result == "itemMissing") result = "useNoEffect";
                RefreshKitchen();
                Say(_party[_active], TextFor($"kitchen.{result}"));
                return;
            }

            if (_kitchenState.Refusal(target.Id, verb, _active) is { } refusal)
            {
                Say(_party[_active], TextFor($"kitchen.{refusal}"));
                return;
            }
            if (!_kitchenState.Contact(target.Id, verb, _active))
            {
                Say(_party[_active], TextFor("yard.unavailable"));
                return;
            }
            if (target.Id == "remains" && verb == "take")
                Say(_party[_active], TextFor(_team[_active] is "syd" or "razor" ? "kitchen.roast" : "kitchen.gross"));
            else if (target.Id == "envelope" && verb == "take")
                Say(_party[_active], TextFor("kitchen.pickedEnvelope"));
            else if (verb == "read" && target.Id == "pepsi")
                Say(_party[_active], TextFor("kitchen.pepsiRead"));
            else if (verb is "open" or "close" or "turnOn" or "turnOff")
            {
                Say(_party[_active], TextFor($"kitchen.{target.Id}.{verb}"));
            }
            RefreshKitchen();
        }

        if (target.Feet == Vector2.Zero) { Act(); return; }
        WalkKitchen(target.Feet, Act);
    }

    private CharacterView? _kitchenEd;
    private enum CheesePhase { Enter, Walk, Look, Comment, Leave }
    private CheesePhase _cheesePhase;

    private void AdvanceCheeseVisit()
    {
        if (_kitchenEd == null)
        {
            if (_kitchenState.CheeseDelay != 0 || !CanInteract || _playing || _arrival != null ||
                _speaker != null || _party[_active].IsMoving || _ed != null || _entrance.Mail.EdEnRoute) return;
            int present = _kitchen.IsAncestorOf(_party[_active])
                ? _active : _party.FindIndex(actor => _kitchen.IsAncestorOf(actor));
            if (present >= 0 && !_entrance.Mail.EdFriendly && present != _active)
                Activate(present);
            _hover.Hide();
            CurrentRoom.Hide();
            _kitchen.Show();
            _hallState = _hallState with { Kitchen = true };
            RefreshHall();
            _kitchenEd = CreateEd();
            _kitchen.GetNode<Node2D>("Party").AddChild(_kitchenEd);
            Place(_kitchenEd, _kitchen, KitchenThreshold, Orientation.Right);
            _cheesePhase = CheesePhase.Enter;
            if (present >= 0)
            {
                if (!_entrance.Mail.EdFriendly)
                {
                    BeginPursuit(_kitchenEd, "intruder");
                    return;
                }
                Say(_kitchenEd, TextFor("kitchen.ally"));
            }
        }
        var visitor = _kitchenEd;
        if (visitor.IsMoving || _speaker != null) return;
        switch (_cheesePhase)
        {
            case CheesePhase.Enter:
                if (!_kitchenLayer.HallReady) return;
                visitor.TryMoveInRoom(new(965, 715));
                _cheesePhase = CheesePhase.Walk;
                break;
            case CheesePhase.Walk:
                Face(visitor, Orientation.Back);
                _kitchenState.Contact("fridge", "open", _active);
                RefreshKitchen();
                Say(visitor, TextFor("kitchen.hungry"));
                _cheesePhase = CheesePhase.Look;
                break;
            case CheesePhase.Look:
                Say(visitor, TextFor(_kitchenState.TakeCheese() ? "kitchen.found" : "kitchen.missing"));
                RefreshKitchen();
                _cheesePhase = CheesePhase.Comment;
                break;
            case CheesePhase.Comment:
                _kitchenState.Contact("fridge", "close", _active);
                RefreshKitchen();
                visitor.TryMoveInRoom(KitchenThreshold);
                _cheesePhase = CheesePhase.Leave;
                break;
            case CheesePhase.Leave:
                EndCheeseVisit();
                break;
        }
    }

    private void EndCheeseVisit()
    {
        Silence();
        _kitchenEd!.QueueFree();
        _kitchenEd = null;
        if (_kitchenState.CheeseDelay == 0) _kitchenState.TakeCheese();
        _kitchenState.Contact("fridge", "close", _active);
        _hallState = _hallState with { Kitchen = false };
        RefreshHall();
        Activate(_active);
    }

    private void RefreshKitchen() => _kitchenLayer.Refresh(_kitchenState, _hallState.Kitchen);
}
