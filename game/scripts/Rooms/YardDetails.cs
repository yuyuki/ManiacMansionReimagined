#nullable enable
using Godot;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Rooms;

public readonly record struct YardState(bool Lifted, bool KeyOnMat, bool DoorOpen, bool MailboxOpen,
    bool KeyInMailbox, bool LetterInside, bool FlagRaised, bool ParcelVisible, bool Scribble, bool StampsVisible, bool VentOpen);

/// <summary>Image coordinates. Resolve overlapping props from front to back before testing grass.</summary>
internal readonly record struct YardDetails(string Id, Vector2 Contact, Vector2 Feet = default)
{
    internal static YardDetails? Hit(Vector2 p, YardEntrance yard)
    {
        var mail = yard.Mail;
        if (yard.KeyOnMat && new Rect2(753, 609, 26, 18).HasPoint(p))
            return new("key", new(766, 619), new(821, 627));
        if (new Rect2(739, 610, 167, 19).HasPoint(p))
            return new("mat", new(771, 619), new(826, 627));
        if (new Rect2(906, 513, 25, 45).HasPoint(p))
            return new("bell", new(919, 536), new(864, 625));
        if (new Rect2(732, 428, 180, 182).HasPoint(p))
            return yard.DoorOpen ? new("door", new(746, 533), new(801, 625))
                : new("door", new(806, 533), new(751, 625));
        if (mail.Open && yard.InMailbox && new Rect2(79, 628, 18, 18).HasPoint(p))
            return new("key", new(88, 638), new(143, 715));
        if ((mail.FlagRaised ? new Rect2(55, 600, 19, 37) : new Rect2(37, 623, 34, 15)).HasPoint(p))
            return new("flag", new(66, 630), new(121, 715));
        if (new Rect2(18, 612, 80, 36).HasPoint(p) ||
            (!mail.Open && new Rect2(81, 604, 15, 9).HasPoint(p)) ||
            (mail.Open && new Rect2(78, 646, 31, 33).HasPoint(p)))
            return new("mailbox", new(86, 633), new(141, 715));
        if (mail.ParcelVisible && new Rect2(81, 680, 66, 45).HasPoint(p))
            return new("parcel", new(112, 700), new(167, 708));
        // The hole and the raised bars are both interactive. Gesture anchors
        // are always expressed at rest, before YardVisuals applies the shift.
        if (new Rect2(1045, 644, 58, 38).HasPoint(p) ||
            yard.VentOpen && new Rect2(1045, 625, 58, 23).HasPoint(p))
            return new("vent", new(1073, 663), new(1128, 705));
        if (new Rect2(549, 645, 83, 55).HasPoint(p))
            return new("shrubs", new(591, 670), new(536, 705));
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
        return new(yard.Lifted, yard.KeyOnMat, yard.DoorOpen, mail.Open, yard.InMailbox, mail.LetterInside, mail.FlagRaised,
            mail.ParcelVisible, mail.Scribble, mail.ParcelVisible && mail.StampsAttached, yard.VentOpen);
    }
}
