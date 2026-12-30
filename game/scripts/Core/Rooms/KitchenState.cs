#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace ManiacMansionReimagined.Core.Rooms;

/// <summary>Shared kitchen fixtures and the three characters' personal items.</summary>
internal sealed class KitchenState
{
    internal static readonly string[] WorldItems =
        ["batteries", "flashlight", "envelope", "cheese", "lettuce", "bottles", "pepsi", "chainsaw", "jar", "waterJar", "hamster", "remains", "quarter"];
    private static readonly string[] AvailableItems =
        ["batteries", "flashlight", "cheese", "lettuce", "bottles", "pepsi", "chainsaw"];
    private readonly HashSet<string> _available = new(AvailableItems, StringComparer.Ordinal);
    private readonly HashSet<string>[] _bags = [new(StringComparer.Ordinal), new(StringComparer.Ordinal), new(StringComparer.Ordinal)];

    internal double? CheeseDelay { get; private set; }
    internal bool HamsterInMicrowave { get; private set; }
    internal bool Exploded { get; private set; }
    internal bool EnvelopeTorn => EnvelopeOpened && !EnvelopeHeated;
    internal bool EnvelopeOpened { get; private set; }
    private double _batterySeconds = 60;

    internal void SetFridgeForEdna(bool open) => FridgeOpen = open;
    internal void InterruptCheeseVisit() => CheeseDelay = -1;

#if DEBUG
    internal void GrantTestItem(int actor, string item)
    {
        if (!WorldItems.Contains(item)) return;
        _available.Remove(item);
        foreach (var bag in _bags) bag.Remove(item);
        if (item is "jar" or "waterJar")
        {
            foreach (var bag in _bags) { bag.Remove("jar"); bag.Remove("waterJar"); }
            _available.Remove("jar");
            WaterJarInMicrowave = false;
            JarFilled = item == "waterJar";
            _jarHotRemaining = 0;
        }
        if (item == "hamster") HamsterInMicrowave = Exploded = false;
        if (item == "envelope") EnvelopeInMicrowave = EnvelopeOpened = EnvelopeHeated = false;
        if (item == "batteries") { FlashlightPowered = FlashlightOn = false; _batterySeconds = 60; }
        _bags[actor].Add(item);
    }
#endif

    internal bool TakeCheese()
    {
        CheeseDelay = -1;
        return _available.Remove("cheese");
    }

    internal bool Give(int from, int to, string item)
    {
        if (from == to || !_bags[from].Remove(item)) return false;
        _bags[to].Add(item);
        return true;
    }

    internal string OpenEnvelope(int actor)
    {
        if (!HasItem(actor, "envelope") || EnvelopeOpened) return "alreadyOpen";
        EnvelopeOpened = true;
        _bags[actor].Add("quarter");
        return EnvelopeHeated ? "quarterFound" : "envelopeTorn";
    }

    internal bool FridgeOpen { get; private set; }
    internal bool MicrowaveOpen { get; private set; }
    internal bool MicrowaveOn { get; private set; }
    internal bool FaucetOn { get; private set; }
    internal bool DiningDoorOpen { get; private set; }
    internal bool FlashlightPowered { get; private set; }
    internal bool FlashlightOn { get; private set; }
    internal bool EnvelopeHeated { get; private set; }
    internal bool JarFilled { get; private set; }
    internal bool EnvelopeInMicrowave { get; private set; }
    internal bool WaterJarInMicrowave { get; private set; }
    internal int MicrowaveContentsCode => HamsterInMicrowave ? 1 : (EnvelopeInMicrowave ? 2 : 0) | (WaterJarInMicrowave ? 4 : 0);
    internal bool JarHot => _jarHotRemaining > 0;
    private double _microwaveCycleRemaining;
    private double _jarHotRemaining;

    internal IEnumerable<string> Bag(int actor) => _bags[actor];
    internal bool HasItem(int actor, string item) => _bags[actor].Contains(item);
    internal bool IsAvailable(string item) => _available.Contains(item);

    internal IEnumerable<string> Choices(string target, int actor)
    {
        switch (target)
        {
            case "diningDoor":
                yield return DiningDoorOpen ? "close" : "open";
                yield return "inspect";
                break;
            case "fridge":
                yield return FridgeOpen ? "close" : "open";
                yield return "inspect";
                break;
            case "microwave":
                yield return MicrowaveOpen ? "close" : "open";
                yield return "use";
                yield return MicrowaveOn ? "turnOff" : "turnOn";
                yield return "inspect";
                break;
            case "faucet":
                yield return FaucetOn ? "close" : "open";
                yield return "use";
                yield return "inspect";
                break;
            case "stove":
                // Both attempts are refused, so the stove stays closed and off.
                yield return "open";
                yield return "turnOn";
                yield return "use";
                yield return "inspect";
                break;
            case "knives":
                yield return "take";
                yield return "inspect";
                break;
            case "hamster" when MicrowaveOpen && HamsterInMicrowave && !Exploded:
            case "remains" when MicrowaveOpen && Exploded:
            case "flashlight" when _available.Contains("flashlight"):
            case "batteries" when _available.Contains("batteries"):
            case "chainsaw" when _available.Contains("chainsaw"):
                yield return "take";
                yield return "inspect";
                break;
            case "flashlight" when HasItem(actor, "flashlight"):
                yield return FlashlightOn ? "turnOff" : "turnOn";
                yield return "use";
                yield return "inspect";
                break;
            case "envelope" when EnvelopeInMicrowave && MicrowaveOpen:
            case "jar" when WaterJarInMicrowave && MicrowaveOpen:
                yield return "take";
                yield return "inspect";
                break;
            case "jar" when HasItem(actor, "jar") || HasItem(actor, "waterJar"):
                yield return "inspect";
                break;
            case "cheese" or "lettuce" or "bottles" or "pepsi"
                when FridgeOpen && _available.Contains(target):
                yield return "take";
                yield return target == "pepsi" ? "read" : "inspect";
                break;
            case "chainsaw" when HasItem(actor, "chainsaw"):
                yield return "turnOn";
                yield return "use";
                yield return "inspect";
                break;
            case "blood":
            case "window":
                yield return "inspect";
                break;
        }
    }

    internal string? Refusal(string target, string verb, int actor) => (target, verb) switch
    {
        ("stove", "open" or "close" or "turnOn" or "turnOff") => "stoveNo",
        ("stove", "use") => "stoveUse",
        ("knives", "take") => "knivesNo",
        ("flashlight", "turnOn") when _batterySeconds <= 0 => "spent",
        ("microwave", "turnOn") when Exploded => "alreadyCooked",
        ("flashlight", "turnOn") when !FlashlightPowered => "flashlightBatteries",
        ("flashlight", "turnOn") when !HasItem(actor, "flashlight") => "unavailable",
        ("microwave", "turnOn") when MicrowaveOn => "microwaveBusy",
        ("microwave", "turnOn") when MicrowaveContentsCode == 0 => "microwaveEmpty",
        ("microwave", "turnOn") when MicrowaveContentsCode == 2 => "microwaveNeedLiquid",
        ("microwave", "use") => "selectItem",
        ("chainsaw", "use" or "turnOn") => "chainsawGas",
        ("faucet", "use") when !FaucetOn => "faucetOff",
        ("faucet", "use") when !HasItem(actor, "jar") => "needJar",
        ("jar", "take") when WaterJarInMicrowave && JarHot => "jarHot",
        _ => null
    };

    internal bool Contact(string target, string verb, int actor)
    {
        if (verb == "inspect" || !Choices(target, actor).Contains(verb) || Refusal(target, verb, actor) != null)
            return false;

        switch (target)
        {
            case "diningDoor": DiningDoorOpen = verb == "open"; break;
            case "fridge":
                FridgeOpen = verb == "open";
                if (FridgeOpen) CheeseDelay ??= 63;
                break;
            case "hamster" or "remains" when verb == "take":
                HamsterInMicrowave = Exploded = false;
                _bags[actor].Add(target);
                break;
            case "microwave":
                if (verb == "open")
                {
                    MicrowaveOpen = true;
                    MicrowaveOn = false;
                    _microwaveCycleRemaining = 0;
                }
                else if (verb == "close")
                {
                    MicrowaveOpen = false;
                    MicrowaveOn = false;
                    _microwaveCycleRemaining = 0;
                }
                else if (verb == "turnOff")
                {
                    MicrowaveOn = false;
                    _microwaveCycleRemaining = 0;
                }
                else
                {
                    MicrowaveOpen = false;
                    MicrowaveOn = true;
                    _microwaveCycleRemaining = 4;
                }
                break;
            case "faucet": FaucetOn = verb == "open"; break;
            case "flashlight" when verb is "turnOn" or "turnOff": FlashlightOn = verb == "turnOn"; break;
            case "envelope" when verb == "take":
                EnvelopeInMicrowave = false;
                _bags[actor].Add("envelope");
                break;
            case "batteries" or "flashlight" or "chainsaw" or "cheese" or "lettuce" or "bottles" or "pepsi"
                when verb == "take":
                _available.Remove(target);
                _bags[actor].Add(target);
                break;
            case "jar" when verb == "take":
                WaterJarInMicrowave = false;
                _bags[actor].Add("waterJar");
                break;
        }
        return true;
    }

    internal string? Use(string target, string item, int actor, string character)
    {
        if (!HasItem(actor, item)) return "itemMissing";
        if (target == "flashlight" && item == "batteries" && HasItem(actor, "flashlight") && !FlashlightPowered)
        {
            _bags[actor].Remove("batteries");
            FlashlightPowered = true;
            return "flashlightReady";
        }
        if (target == "microwave" && item is not ("envelope" or "waterJar" or "hamster")) return "microwaveNoItem";
        if (target == "microwave" && item == "hamster" && character is not ("razor" or "syd"))
            return "hamsterRefused";
        if (target == "microwave" && !MicrowaveOpen) return "microwaveClosed";
        if (target == "microwave" && HamsterInMicrowave) return "microwaveOccupied";
        if (target == "microwave" && item == "hamster")
        {
            if (MicrowaveContentsCode != 0) return "microwaveOccupied";
            _bags[actor].Remove(item);
            HamsterInMicrowave = true;
            return "itemInMicrowave";
        }
        if (target == "microwave" && item == "envelope")
        {
            if (EnvelopeTorn) return "envelopeUnusable";
            if (EnvelopeInMicrowave || EnvelopeHeated) return "envelopeSticky";
            _bags[actor].Remove(item);
            EnvelopeInMicrowave = true;
            return "itemInMicrowave";
        }
        if (target == "microwave" && item == "waterJar")
        {
            if (WaterJarInMicrowave) return "microwaveBusy";
            _bags[actor].Remove(item);
            WaterJarInMicrowave = true;
            return "itemInMicrowave";
        }
        if (target == "faucet" && item == "jar" && !FaucetOn) return "faucetOff";
        if (target == "faucet" && item == "jar" && FaucetOn)
        {
            _bags[actor].Remove("jar");
            _bags[actor].Add("waterJar");
            JarFilled = true;
            return "jarFilled";
        }
        return "useNoEffect";
    }

    internal bool Advance(double delta)
    {
        bool finished = false;
        if (CheeseDelay is > 0) CheeseDelay = Math.Max(0, CheeseDelay.Value - delta);
        if (FlashlightOn)
        {
            _batterySeconds = Math.Max(0, _batterySeconds - delta);
            if (_batterySeconds == 0) FlashlightOn = FlashlightPowered = false;
        }
        if (MicrowaveOn && HamsterInMicrowave && !Exploded && _microwaveCycleRemaining - delta <= 1)
        {
            Exploded = true;
            finished = true;
        }
        if (_microwaveCycleRemaining > 0 && MicrowaveOn)
        {
            if (delta >= _microwaveCycleRemaining)
            {
                double excess = delta - _microwaveCycleRemaining;
                _microwaveCycleRemaining = 0;
                MicrowaveOn = false;
                if (WaterJarInMicrowave) _jarHotRemaining = 60;
                if (MicrowaveContentsCode == 6) EnvelopeHeated = true;
                if (_jarHotRemaining > 0) _jarHotRemaining = Math.Max(0, _jarHotRemaining - excess);
                finished = true;
            }
            else _microwaveCycleRemaining -= delta;
        }
        else if (_jarHotRemaining > 0)
        {
            _jarHotRemaining = Math.Max(0, _jarHotRemaining - delta);
            finished = !JarHot;
        }
        return finished;
    }

    internal string Look(string target) => target switch
    {
        "flashlight" when _batterySeconds <= 0 => "spent",
        "microwave" when Exploded => "alreadyCooked",
        "jar" when WaterJarInMicrowave => JarHot ? "jarHot" : "item.waterJar",
        "fridge" when FridgeOpen => "fridgeOpenLook",
        "envelope" when EnvelopeHeated => "envelopeHeatedLook",
        "microwave" when EnvelopeInMicrowave && EnvelopeHeated => "microwaveHeatedLook",
        "flashlight" when FlashlightPowered => "flashlightReadyLook",
        "faucet" when FaucetOn => "faucetOnLook",
        _ => $"{target}.look"
    };

    internal sealed record State(bool FridgeOpen, bool MicrowaveOpen, bool MicrowaveOn, bool FaucetOn,
        bool DiningDoorOpen, bool FlashlightPowered, bool FlashlightOn, bool EnvelopeHeated, bool JarFilled,
        string[] Available, string[][] Bags, bool EnvelopeInMicrowave = false, bool WaterJarInMicrowave = false,
        double MicrowaveCycleRemaining = 0, double JarHotRemaining = 0,
        double? CheeseDelay = null, bool HamsterInMicrowave = false, bool Exploded = false,
        double BatterySeconds = 60, bool EnvelopeOpened = false);

    internal State Snapshot() => new(FridgeOpen, MicrowaveOpen, MicrowaveOn, FaucetOn, DiningDoorOpen,
        FlashlightPowered, FlashlightOn, EnvelopeHeated, JarFilled, [.. _available], _bags.Select(x => x.ToArray()).ToArray(),
        EnvelopeInMicrowave, WaterJarInMicrowave, _microwaveCycleRemaining, _jarHotRemaining,
        CheeseDelay, HamsterInMicrowave, Exploded, _batterySeconds, EnvelopeOpened);

    internal void Restore(State state)
    {
        if (state.Available == null || state.Bags == null || state.Bags.Length != 3 ||
            state.Available.Any(item => item is not ("jar" or "envelope" or "hamster") && !AvailableItems.Contains(item, StringComparer.Ordinal)) ||
            state.Bags.Any(bag => bag == null || bag.Any(item => !WorldItems.Contains(item, StringComparer.Ordinal))) ||
            state.CheeseDelay is < -1 or > 63 || state.BatterySeconds is < 0 or > 60 ||
            state.Exploded && !state.HamsterInMicrowave ||
            state.HamsterInMicrowave && (state.EnvelopeInMicrowave || state.WaterJarInMicrowave) ||
            !double.IsFinite(state.MicrowaveCycleRemaining) || state.MicrowaveCycleRemaining is < 0 or > 4 ||
            !double.IsFinite(state.JarHotRemaining) || state.JarHotRemaining is < 0 or > 60)
            throw new ArgumentException("Invalid kitchen state.", nameof(state));
        CheeseDelay = state.CheeseDelay;
        HamsterInMicrowave = state.HamsterInMicrowave;
        Exploded = state.Exploded;
        _batterySeconds = state.BatterySeconds;
        EnvelopeOpened = state.EnvelopeOpened;
        FridgeOpen = state.FridgeOpen;
        MicrowaveOpen = state.MicrowaveOpen;
        MicrowaveOn = state.MicrowaveOn && state.MicrowaveCycleRemaining > 0;
        FaucetOn = state.FaucetOn;
        DiningDoorOpen = state.DiningDoorOpen;
        FlashlightPowered = state.FlashlightPowered;
        FlashlightOn = state.FlashlightOn;
        EnvelopeHeated = state.EnvelopeHeated;
        JarFilled = state.JarFilled;
        EnvelopeInMicrowave = state.EnvelopeInMicrowave;
        WaterJarInMicrowave = state.WaterJarInMicrowave;
        _microwaveCycleRemaining = state.MicrowaveCycleRemaining;
        _jarHotRemaining = state.JarHotRemaining;
        _available.Clear();
        // Ignore retired countertop pickups in pre-migration saves. Keep acquired items.
        _available.UnionWith(state.Available.Intersect(AvailableItems));
        foreach (var bag in _bags) bag.Clear();
        for (int i = 0; i < _bags.Length; i++) _bags[i].UnionWith(state.Bags[i]);
    }
}
