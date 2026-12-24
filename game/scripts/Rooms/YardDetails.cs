#nullable enable
using Godot;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Rooms;

public readonly record struct YardState(bool Lifted, bool KeyOnMat, bool DoorOpen, bool MailboxOpen,
    bool KeyInMailbox, bool FlagRaised, bool ParcelVisible, bool Scribble, bool StampsVisible, bool VentOpen);

/// <summary>Image coordinates. Resolve overlapping props from front to back before testing grass.</summary>
internal readonly record struct YardDetails(string Id, Vector2 Contact, Vector2 Feet = default)
{
    internal static YardDetails? Hit(Vector2 p, YardEntrance yard)
    {
        var mail = yard.Mail;
        if (yard.KeyOnMat && new Rect2(758, 609, 35, 18).HasPoint(p))
            return new("key", new(773, 619), new(828, 627));
        if (new Rect2(739, 610, 167, 19).HasPoint(p))
            return new("mat", new(754, 621), new(809, 629));
        if (new Rect2(906, 513, 25, 45).HasPoint(p))
            return new("bell", new(919, 536), new(864, 625));
        if (new Rect2(732, 428, 180, 182).HasPoint(p))
            return new("door", new(806, 533), new(751, 625));
        if (mail.Open && yard.InMailbox && new Rect2(66, 618, 39, 28).HasPoint(p))
            return new("key", new(79, 632), new(134, 715));
        if (new Rect2(34, mail.FlagRaised ? 584 : 622, 36, mail.FlagRaised ? 50 : 19).HasPoint(p))
            return new("flag", new(42, 632), new(97, 715));
        if (new Rect2(16, 602, 93, mail.Open ? 77 : 50).HasPoint(p))
            return new("mailbox", new(86, 633), new(141, 715));
        if (mail.ParcelVisible && new Rect2(81, 680, 66, 45).HasPoint(p))
            return new("parcel", new(112, 700), new(167, 708));
        if (new Rect2(1045, 644, 58, 38).HasPoint(p))
            return new("vent", new(1073, 663), new(1128, 705));
        if (new Rect2(549, 645, 83, 55).HasPoint(p))
            return new("shrubs", new(591, 670), new(646, 705));
        if (new Rect2(1009, 640, 64, 60).HasPoint(p))
            return new("shrubs", new(1042, 670), new(1097, 705));
        if (new Rect2(1465, 548, 207, 183).HasPoint(p)) return new("back", p);
        if (new Rect2(1422, 83, 122, 128).HasPoint(p)) return new("moon", p);
        if (new Rect2(398, 0, 217, 390).HasPoint(p)) return new("tower", p);
        if (new Rect2(700, 628, 236, 83).HasPoint(p)) return new("steps", p);
        if (new Rect2(211, 607, 1230, 73).HasPoint(p)) return new("wall", p);
        if (new Rect2(322, 400, 1030, 22).HasPoint(p)) return new("lights", p);
        if (new Rect2(300, 427, 1035, 179).HasPoint(p) || new Rect2(710, 173, 457, 189).HasPoint(p))
            return new("windows", p);
        return null;
    }

    internal static YardState Snapshot(YardEntrance yard)
    {
        var mail = yard.Mail;
        return new(yard.Lifted, yard.KeyOnMat, yard.DoorOpen, mail.Open, yard.InMailbox, mail.FlagRaised,
            mail.ParcelVisible, mail.Scribble, mail.ParcelVisible && mail.StampsAttached, yard.VentOpen);
    }
}
