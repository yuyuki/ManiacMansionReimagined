using System.Collections.Generic;
using Godot;

namespace ManiacMansionReimagined.Rooms;

internal static class YardPath
{
    // Back edge of the lawn in room_01 pixels, with clearance for the shoes.
    private static readonly Vector2[] Edge =
    [
        new(0, 727), new(80, 727), new(115, 684), new(490, 684),
        new(530, 705), new(600, 705), new(610, 718), new(1035, 718),
        new(1050, 705), new(1100, 705), new(1130, 684), new(1672, 684)
    ];
    private static readonly Vector2 Steps = new(822, 718);

    internal static bool TryLawn(Vector2 point, out Vector2 feet)
    {
        feet = point.Clamp(new Vector2(24, 0), new Vector2(1648, 935));
        for (int i = 1; i < Edge.Length; i++)
        {
            var a = Edge[i - 1];
            var b = Edge[i];
            if (feet.X > b.X) continue;
            float edge = Mathf.Remap(feet.X, a.X, b.X, a.Y, b.Y);
            if (feet.Y < edge - 8) return false;
            feet.Y = Mathf.Max(feet.Y, edge);
            return true;
        }
        return false;
    }

    public static Queue<Vector2> Route(Vector2 from, Vector2 to)
    {
        var path = new Queue<Vector2>();
        static bool OnSteps(Vector2 p) => p.X is >= 730 and <= 915 && p.Y < Steps.Y;
        if (OnSteps(from) && !OnSteps(to))
        {
            path.Enqueue(Steps);
            from = Steps;
        }
        if (!OnSteps(from))
        {
            var end = OnSteps(to) ? Steps : to;
            FollowLawn(from, end, path);
            if (end != to) path.Enqueue(end);
        }
        path.Enqueue(to);
        return path;
    }

    // Split only where a straight segment would cut through a bush or stair post.
    private static void FollowLawn(Vector2 from, Vector2 to, Queue<Vector2> path)
    {
        float largest = 0.01f;
        Vector2 corner = default;
        foreach (var p in Edge)
        {
            if (p.X <= Mathf.Min(from.X, to.X) || p.X >= Mathf.Max(from.X, to.X)) continue;
            float overlap = p.Y - Mathf.Remap(p.X, from.X, to.X, from.Y, to.Y);
            if (overlap <= largest) continue;
            largest = overlap;
            corner = p;
        }
        if (corner == default) return;
        FollowLawn(from, corner, path);
        path.Enqueue(corner);
        FollowLawn(corner, to, path);
    }
}
