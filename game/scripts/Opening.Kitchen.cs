#nullable enable
using System.Linq;
using Godot;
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
        if (_pendingUse is { } target)
        {
            _modal.Hide();
            ChooseKitchen(target, "use", item);
            return;
        }

        if (item is "flashlight" or "chainsaw")
        {
            var verbs = KitchenChoices(item);
            _wheelCenter = GetLocalMousePosition();
            ResetWheel();
            for (int i = 0; i < verbs.Length; i++)
            {
                string verb = verbs[i];
                AddSector(verb, i, verbs.Length, TextFor($"yard.{verb}"), () =>
                {
                    _modal.Hide();
                    CancelCommand();
                    ChooseKitchen(new YardDetails(item, _party[_active].Position), verb);
                });
            }
            return;
        }
        _selectedItem = item;
        _modal.Hide();
        Say(_party[_active], TextFor("kitchen.itemSelected").Replace("{item}", TextFor($"kitchen.item.{item}")));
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

            if (verb == "use")
            {
                if (item == null)
                {
                    string message = _kitchenState.Refusal(target.Id, verb, _active) ?? "selectItem";
                    Say(_party[_active], TextFor($"kitchen.{message}"));
                    return;
                }
                string? result = _kitchenState.Use(target.Id, item, _active);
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
            if (verb == "read" && target.Id == "pepsi")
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

    private void RefreshKitchen() => _kitchenLayer.Refresh(_kitchenState, _hallState.Kitchen);
}
