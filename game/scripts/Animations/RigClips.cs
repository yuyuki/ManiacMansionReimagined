#nullable enable
using System;
using System.Collections.Generic;
using Godot;

namespace ManiacMansionReimagined.Animations;

/// <summary>Bind only actions supported by the loaded rig, including stationary actors.</summary>
internal static class RigClips
{
    public static ClipCatalog Read(AnimationPlayer player)
    {
        var clips = new List<ClipDefinition>();
        var anchors = new Dictionary<string, RoomAnchor> { ["ground"] = new(0, 0) };
        foreach (var direction in Enum.GetValues<Orientation>())
        {
            var suffix = direction switch
            {
                Orientation.Front => "_front",
                Orientation.Back => "_back",
                _ => ""
            };
            foreach (var id in new[] { "idle", "walk", "speak", "fear", "surprise" })
            {
                var name = id + suffix;
                if (!player.HasAnimation(name)) continue;
                var animation = player.GetAnimation(name);
                var duration = (float)animation.Length;
                var loop = id is "idle" or "walk" or "speak";
                if (!float.IsFinite(duration) || duration <= 0 ||
                    loop != (animation.LoopMode != Animation.LoopModeEnum.None)) continue;
                clips.Add(new(id, direction, name, duration, loop, direction == Orientation.Left,
                    ClipFallback.Refuse, anchors));
            }
        }
        return new ClipCatalog(clips);
    }
}
