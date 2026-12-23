#nullable enable
using System;
using Godot;
using ManiacMansionReimagined.Characters;

namespace ManiacMansionReimagined.Animations;

/// <summary>Run the demo with -- --verify-expressions to sample the real imported rigs.</summary>
internal static class ExpressionChecks
{
    public static void Run(Node parent)
    {
        string french = ExpressionDemo.Language("fr").GetMessage("expressions.line");
        string english = ExpressionDemo.Language("en").GetMessage("expressions.line");
        if (string.IsNullOrWhiteSpace(french) || string.IsNullOrWhiteSpace(english) || french == english)
            throw new InvalidOperationException("Missing French or English line");
        foreach (var id in ExpressionDemo.Cast)
        {
            foreach (var direction in Enum.GetValues<Orientation>())
                Inspect(parent, id, direction, french, english);
            GD.Print($"OK: {id} expressions");
        }
    }

    private static void Inspect(Node parent, string id, Orientation direction, string french, string english)
    {
        void Check(bool success, string scenario)
        {
            if (!success) throw new InvalidOperationException($"{id}/{direction}: {scenario}");
        }

        var actor = ExpressionDemo.Spawn(parent, id, direction);
        var other = ExpressionDemo.Spawn(parent, id, direction);
        var player = actor.Rig!.GetNode<AnimationPlayer>("AnimationPlayer");
        var second = other.Rig!.GetNode<AnimationPlayer>("AnimationPlayer");
        var origin = actor.Transform;
        var tentacle = id.EndsWith("_tentacle", StringComparison.Ordinal);
        var suffix = direction switch { Orientation.Front => "_front", Orientation.Back => "_back", _ => "" };
        var sprite = direction switch
        {
            Orientation.Front => "Front",
            Orientation.Back => "Back",
            _ => tentacle ? "Right" : "Skeleton/Hip/Chest/Head/Art"
        };
        var material = (ShaderMaterial)actor.Rig.GetNode<Sprite2D>(sprite).Material;
        var secondMaterial = (ShaderMaterial)other.Rig.GetNode<Sprite2D>(sprite).Material;
        float Jaw() => material.GetShaderParameter("jaw").AsSingle();
        float Reaction() => material.GetShaderParameter("reaction").AsSingle();
        bool Idle() => player.CurrentAnimation == "idle" + suffix && actor.CurrentLine == null;
        player.Advance(0);
        second.Advance(0);
        Check(Idle() && actor.Rig.Scale.X == (direction == Orientation.Left ? -1 : 1), "stable orientation");
        Check(actor.BeginDialogue(" ") == null && Idle(), "empty line refused");
        var first = actor.BeginDialogue(french);
        Check(first != null && player.CurrentAnimation == "speak" + suffix, "speech begins");
        player.Advance(0.16);
        var visible = !tentacle && direction != Orientation.Back;
        Check(visible ? Jaw() > 0.6f : Jaw() == 0 && Reaction() > 0,
            "open mouth or body pulse");
        Check(second.CurrentAnimation == "idle" + suffix && other.CurrentLine == null
            && Mathf.IsZeroApprox(secondMaterial.GetShaderParameter("jaw").AsSingle())
            && Mathf.IsZeroApprox(secondMaterial.GetShaderParameter("reaction").AsSingle()), "isolated instances");
        var next = actor.BeginDialogue(english);
        actor.EndDialogue(first!);
        Check(next != null && actor.CurrentLine?.Text == english && Math.Abs(player.CurrentAnimationPosition - 0.16) < 0.001,
            "late end ignored, speech phase preserved");
        player.Advance(0.08);
        Check(Mathf.IsZeroApprox(Jaw()), "mouth closes between syllables");
        // From 0.24 s, cross the 0.62 s loop boundary to the next open syllable at 0.16 s.
        player.Advance(0.54);
        Check(player.IsPlaying() && actor.CurrentLine != null, "line loops");
        Check(visible ? Jaw() > 0.6f : Reaction() > 0, "active syllable at dismissal");
        actor.EndDialogue(next!);
        Check(Mathf.IsZeroApprox(Jaw()) && Mathf.IsZeroApprox(Reaction()), "immediate release at dismissal");
        Check(Idle(), "dismissal restores stable idle");

        foreach (var action in new[] { "fear", "surprise" })
        {
            var line = actor.BeginDialogue(french);
            Check(line != null && actor.PlayClip(action, direction, AnimationPriority.Action, ClipFallback.Refuse) ==
                ClipRequestResult.Played, "reaction interrupts line");
            actor.EndDialogue(line!);
            player.Advance(0.16);
            var reaction = Reaction();
            Check(player.CurrentAnimation == action + suffix && actor.CurrentLine == null &&
                (action == "fear" ? reaction < 0 : reaction > 0), "reaction pose");
            Check(actor.PlayClip("idle", direction, AnimationPriority.Idle, ClipFallback.Refuse) ==
                ClipRequestResult.BlockedByPriority, "low priority blocked");
            actor.CancelPlayback();
            player.Advance(0.2);
            Check(Idle() && Mathf.IsZeroApprox(Jaw()),
                $"reaction cancelled (clip={player.CurrentAnimation}, line={actor.CurrentLine?.Text ?? "<none>"}, jaw={Jaw():F3}, reaction={Reaction():F3})");
            actor.PlayClip(action, direction, AnimationPriority.Action, ClipFallback.Refuse);
            player.Advance(0);
            player.Advance(player.CurrentAnimationLength + 0.05);
            Check(Idle() && actor.Transform == origin, "reaction completes without drift");
        }

        actor.BeginDialogue(english);
        parent.RemoveChild(actor);
        parent.AddChild(actor);
        Check(Idle() && actor.Transform == origin, "re-entry clears line");
        actor.Free();
        other.Free();
    }
}
