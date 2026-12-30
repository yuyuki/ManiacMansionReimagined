using Godot;

namespace ManiacMansionReimagined.Rooms;

/// <summary>Prop states in the source image coordinates used by YardDetails and YardVisuals.</summary>
internal partial class YardLayer : Node2D
{
    internal YardState State { get; set; }
    internal YardState Before { get; set; }
    internal Vector2 Contact { get; set; }
    internal string Verb { get; set; } = "";
    internal string Target { get; set; } = "";
    internal float Phase { get; set; } = -1;

    public override void _Draw()
    {
        var image = GetParent<RoomView>().Texture;
        DrawParcel(image);
        DrawMailbox(image);
        DrawDoor(image, Mathf.Max(VisitDoor, Opening("door", Before.DoorOpen, State.DoorOpen)));
        if (State.Lifted) DrawMat(image);
        DrawVent(image);
        DrawRect(new Rect2(911, 522, 16, 29), new Color("3b2334"));
        DrawRect(new Rect2(912, 523, 14, 27), new Color("99522d"), false, 2);
        bool pressed = Verb == "ring" && Phase is >= 0 and < 1;
        DrawCircle(new(919, 536), pressed ? 4 : 5, new Color(pressed ? "bc782d" : "ffcb58"));
        if (pressed)
        {
            float flash = Mathf.Sin(Phase * Mathf.Pi);
            for (int i = 1; i <= 5; i++)
                DrawCircle(new(932, 435), 11 * i, new Color(1, .71f, .22f, .15f * flash));
        }
        if (Phase < 0) return;
        if (Verb == "part")
        {
            var patch = new Rect2(Contact.X - 21, Contact.Y - 23, 42, 30);
            var shift = LeavesShift(Contact, Phase);
            DrawTextureRectRegion(image, patch, new Rect2(306, 647, 42, 30));
            DrawTextureRectRegion(image, new Rect2(patch.Position + shift, patch.Size), patch);
        }
    }

    private float Opening(string target, bool before, bool after) =>
        Target == target && Phase >= 0 ? Mathf.Lerp(before ? 1f : 0f, after ? 1f : 0f, Phase) : after ? 1 : 0;

    internal static Vector2 LeavesShift(Vector2 contact, float phase) =>
        new Vector2(contact.X < 800 ? 1 : -1, .15f) * (15 * Mathf.Sin(Mathf.Pi * phase));

    internal static Vector2 VentShift(float opening) => new(0, -23 * opening);

    private void DrawVent(Texture2D image)
    {
        float opening = Opening("vent", Before.VentOpen, State.VentOpen);
        var shift = VentShift(opening);
        if (Verb == "tap" && Phase is >= 0 and < 1)
            shift.X += 2 * Mathf.Sin(Phase * Mathf.Tau * 3) * Mathf.Abs(2 * Phase - 1);
        if (shift.IsZeroApprox()) return;
        // Keep the leaves that overlap the lower left of the grille in place.
        Vector2[] bars = [new(1048, 648), new(1095, 648), new(1095, 677), new(1077, 677),
            new(1073, 670), new(1060, 668), new(1058, 660), new(1048, 656)];
        DrawColoredPolygon(bars, new Color("06071c"));
        DrawSetTransform(shift, 0);
        DrawPaintedPart(image, Vector2.Zero, bars);
        DrawSetTransformMatrix(Transform2D.Identity);
    }

    private void DrawParcel(Texture2D image)
    {
        bool turning = Target == "parcel" && Verb == "turn" && Phase is >= 0 and < 1;
        if (!State.ParcelVisible || turning)
            DrawTextureRectRegion(image, new(80, 679, 68, 46), new(150, 679, 68, 46));
        if (!State.ParcelVisible) return;
        if (!turning)
        {
            DrawLabel(State.Scribble);
            DrawStamps();
            return;
        }
        // Project two adjacent faces of the carton about its vertical centre.
        // The narrow end becomes the left face as the address turns out of view.
        float angle = Mathf.Atan2(27, 35) + Phase * Mathf.Pi;
        float front = 44.2f * Mathf.Abs(Mathf.Cos(angle));
        float side = 44.2f * Mathf.Abs(Mathf.Sin(angle));
        float left = 114 - (front + side) / 2;
        bool endFirst = angle > Mathf.Pi / 2 && angle < Mathf.Pi;
        float seam = left + (endFirst ? side : front);
        float sideX = endFirst ? left : seam;
        if (side > .1f)
        {
            DrawTextureRectRegion(image, new(sideX, 682, side, 40), new(118, 682, 27, 40));
            DrawSetTransform(new(sideX - 118 * side / 27, 0), 0, new(side / 27, 1));
            DrawStamps();
            DrawSetTransformMatrix(Transform2D.Identity);
        }
        if (front < .1f) return;
        float x = endFirst ? seam : left;
        DrawTextureRectRegion(image, new(x, 682, front, 41), new(83, 682, 35, 41));
        DrawSetTransform(new(x - 83 * front / 35, 0), 0, new(front / 35, 1));
        DrawLabel(angle < Mathf.Pi / 2 ? Before.Scribble : State.Scribble);
        DrawSetTransformMatrix(Transform2D.Identity);
    }

    private void DrawLabel(bool scribble)
    {
        DrawRect(new Rect2(95, 687, 21, 14), new Color("cc9b62"));
        if (scribble)
            DrawPolyline([new(96, 698), new(99, 690), new(105, 697), new(109, 689), new(113, 698)],
                new Color("34244c"), 2);
        else
        {
            DrawRect(new Rect2(96, 688, 18, 11), new Color("fff3c2"));
            DrawLine(new(98, 691), new(111, 691), new Color("563944"), 2);
            DrawLine(new(98, 695), new(106, 695), new Color("563944"), 1);
        }
    }

    private void DrawStamps()
    {
        if (!State.StampsVisible) return;
        DrawRect(new Rect2(118, 686, 10, 8), new Color("fff3c2"));
        DrawRect(new Rect2(119, 687, 8, 6), new Color("ee5852"));
    }

    public float VisitDoor { get; internal set; }

    internal static Vector2 Handle(float opening) =>
        new(737 + 69 * Mathf.Cos(opening * 1.44f), 533 - Mathf.Sin(opening * 1.44f));

    private void DrawDoor(Texture2D image, float opening)
    {
        if (opening <= 0) return;
        // Reuse the painted left leaf, pivoting into the dark hallway.
        const float hinge = 737, seam = 823, top = 441, bottom = 608;
        float angle = opening * 1.44f;
        float edge = hinge + (seam - hinge) * Mathf.Cos(angle);
        float inset = 11 * Mathf.Sin(angle);
        DrawRect(new Rect2(hinge, top, seam - hinge, bottom - top), new Color("120d23"));
        var size = image.GetSize();
        DrawPolygon([new(hinge, top), new(edge, top + inset), new(edge, bottom - inset), new(hinge, bottom)],
            [Colors.White.Darkened(.45f * opening)],
            [new Vector2(hinge, top) / size, new Vector2(seam, top) / size,
             new Vector2(seam, bottom) / size, new Vector2(hinge, bottom) / size], image);
        DrawLine(new(edge, top + inset), new(edge, bottom - inset), new Color("62250e"), 3 * opening);
    }

    private const float Crease = 782, Radius = 3.3f;

    // The bend consumes part of the fabric. The rest lies tangent to the arc.
    internal static Vector2 MatPoint(Vector2 source, float phase)
    {
        float length = Crease - source.X;
        float angle = Mathf.Min(phase * Mathf.Pi, length / Radius);
        float straight = length - Radius * angle;
        float sin = Mathf.Sin(angle), cos = Mathf.Cos(angle);
        return new(Crease - Radius * sin - straight * cos,
            source.Y - Radius * (1 - cos) - straight * sin);
    }

    private void DrawMat(Texture2D image)
    {
        float phase = Target == "mat" && Verb == "turn" && Phase >= 0 ? Phase : 1;
        if (phase <= 0) return;
        // Extend the bare stone at the same height, preserving the lip of the step.
        DrawTextureRectRegion(image, new(738, 613, Crease - 738, 14), new(732, 613, 6, 14));
        if (State.KeyOnMat)
        {
            DrawSetTransform(new(766, 620), 0, Vector2.One * .76f);
            DrawKey(Vector2.Zero);
            DrawSetTransformMatrix(Transform2D.Identity);
        }

        const int steps = 12;
        var rim = new Vector2[steps + 2];
        float bend = Radius * Mathf.Pi * phase;
        for (int i = 0; i <= steps; i++)
        {
            rim[i] = MatPoint(new(Crease - bend * i / steps, 624), phase);
            if (i == 0 || Mathf.Abs(rim[i].X - rim[i - 1].X) < .001f) continue;
            var depth = new Vector2(0, 10);
            DrawColoredPolygon([rim[i - 1], rim[i - 1] - depth, rim[i] - depth, rim[i]],
                new Color("852119").Lerp(new Color("ef8531"), phase * i / steps));
        }
        Vector2[] source = [new(Crease - bend, 614), new(756, 614), new(740, 622),
            new(740, 624), new(Crease - bend, 624)];
        var flap = new Vector2[source.Length];
        for (int i = 0; i < source.Length; i++) flap[i] = MatPoint(source[i], phase);
        if (phase < .499f)
        {
            for (int i = 0; i < source.Length; i++) source[i] /= image.GetSize();
            DrawColoredPolygon(flap, Colors.White, source, image);
        }
        else if (phase > .501f)
        {
            DrawPolygon(flap, [new("e68a38"), new("a54321"), new("c65a23"),
                new("b64b1d"), new("ee8935")]);
            DrawPolyline([flap[0], flap[1], flap[2], flap[3]], new Color("62172a"), 1.5f, true);
        }
        rim[^1] = flap[3];
        DrawPolyline(rim, new Color("611624"), 3, true);
        DrawPolyline(rim, new Color("ff9938"), 1, true);
    }

    private void DrawMailbox(Texture2D image)
    {
        float raised = State.FlagRaised ? 1 : 0;
        if (Phase >= 0 && Verb is "raise" or "lower")
            raised = Mathf.Lerp(Before.FlagRaised ? 1f : 0f, raised, Phase);
        if (raised > 0)
        {
            // The broad left end swings up around the rivet nearest the door.
            DrawTextureRectRegion(image, new(37, 623, 34, 16), new(30, 623, 7, 16));
            DrawSetTransform(new(66, 630), Mathf.Pi / 2 * raised);
            DrawPaintedPart(image, new(66, 630), [
                new(39, 627), new(41, 625), new(44, 626), new(46, 627),
                new(63, 627), new(65, 624), new(68, 625), new(69, 627),
                new(69, 634), new(67, 636), new(64, 635), new(63, 632),
                new(46, 632), new(45, 636), new(42, 638), new(39, 636)]);
            DrawSetTransformMatrix(Transform2D.Identity);
        }
        float opening = Opening("mailbox", Before.MailboxOpen, State.MailboxOpen);
        if (opening <= 0) return;

        // Keep the steel rim. Move the red handle with the door below the hinge.
        DrawTextureRectRegion(image, new(81, 603, 16, 11), new(64, 603, 16, 11));
        DrawColoredPolygon([new(80, 646), new(80, 621), new(83, 615), new(86, 614),
            new(91, 614), new(96, 620), new(96, 646)], new Color("82afcf"));
        DrawPolygon([new(82, 645), new(82, 621), new(85, 616), new(90, 616),
            new(94, 621), new(94, 645)], [new("112344"), new("02091b"), new("02091b"),
            new("091632"), new("132746"), new("294868")]);
        DrawPolyline([new(81, 643), new(81, 621), new(84, 616), new(90, 615)],
            new Color("c4eeff"), 1, true);
        DrawColoredPolygon([new(82, 645), new(82, 639), new(94, 642), new(94, 645)], new Color("284366"));
        if (State.LetterInside)
        {
            DrawRect(new Rect2(83, 630, 10, 7), new Color("ffedc0"));
            DrawPolyline([new(83, 630), new(88, 634), new(93, 630)], new Color("a96c4b"));
        }
        if (State.KeyInMailbox)
        {
            DrawSetTransform(new(88, 639), -.65f, Vector2.One * .48f);
            DrawKey(Vector2.Zero);
            DrawSetTransformMatrix(Transform2D.Identity);
        }

        // Reuse the closed face, foreshortened as it hangs toward the viewer.
        var flap = Flap(opening);
        if (Mathf.Abs(flap.Y.Y) < .02f) return;
        DrawSetTransformMatrix(flap);
        DrawPaintedPart(image, new(79, 646), [
            new(79, 646), new(79, 621), new(82, 615), new(82, 609), new(86, 605),
            new(92, 605), new(95, 609), new(93, 615), new(97, 621), new(97, 646)]);
        DrawSetTransformMatrix(Transform2D.Identity);
        DrawLine(new(79, 646), new(97, 646), new Color("263d60"), 3);
        DrawLine(new(80, 645), new(95, 645), new Color("bde8ff"));
    }

    internal static Transform2D Flap(float opening)
    {
        float angle = opening * 2.404f;
        return new(Vector2.Right, new(-.39f * Mathf.Sin(angle), Mathf.Cos(angle)), new(79, 646));
    }

    private void DrawPaintedPart(Texture2D image, Vector2 pivot, Vector2[] outline)
    {
        var uv = new Vector2[outline.Length];
        for (int i = 0; i < outline.Length; i++)
        {
            uv[i] = outline[i] / image.GetSize();
            outline[i] -= pivot;
        }
        DrawColoredPolygon(outline, Colors.White, uv, image);
    }

    private void DrawKey(Vector2 point)
    {
        var gold = new Color("ffdc4a");
        DrawCircle(point + new Vector2(-7, 0), 6, new Color("422a18"));
        DrawArc(point + new Vector2(-7, 0), 5, 0, Mathf.Tau, 16, gold, 3);
        DrawLine(point, point + new Vector2(13, 0), gold, 4);
        DrawLine(point + new Vector2(10, 0), point + new Vector2(10, 6), gold, 3);
    }
}
