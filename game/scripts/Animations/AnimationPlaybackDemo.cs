#nullable enable
using System;
using Godot;
using ManiacMansionReimagined.Characters;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Animations;

/// <summary>F6 verification of the reader using two instances of the existing rig.</summary>
public partial class AnimationPlaybackDemo : Node2D
{
    private const string ActionId = "verification_action";
    private const string ActionResource = "verification/action";

    public override async void _Ready()
    {
        try
        {
            var actor = GetNode<CharacterView>("ActorA");
            var other = GetNode<CharacterView>("ActorB");
            var rig = actor.GetNode<Node2D>("Rig");
            var otherRig = other.GetNode<Node2D>("Rig");
            var player = actor.GetNode<AnimationPlayer>("Rig/AnimationPlayer");
            var otherPlayer = other.GetNode<AnimationPlayer>("Rig/AnimationPlayer");
            var action = (Animation)player.GetAnimation("walk").Duplicate();
            action.LoopMode = Animation.LoopModeEnum.None;
            var library = new AnimationLibrary();
            if (library.AddAnimation("action", action) != Error.Ok || player.AddAnimationLibrary("verification", library) != Error.Ok)
                throw new InvalidOperationException("Unable to create the verification animation.");

            var profile = ClipCatalog.Profile((float)player.GetAnimation("idle").Length, (float)player.GetAnimation("walk").Length);
            var catalog = new ClipCatalog(new[]
            {
                profile.Find("idle", Orientation.Right)!, profile.Find("idle", Orientation.Left)!,
                profile.Find("walk", Orientation.Right)!, profile.Find("walk", Orientation.Left)!,
                new ClipDefinition(ActionId, Orientation.Right, ActionResource, (float)action.Length, false, false, ClipFallback.Refuse)
            });
            Check(actor.Initialize(450, 820, catalog) && other.Initialize(1300, 820), "Both actors initialize");
            var projection = RoomCoordinateMapper.Fit(1900, 1024, 1900, 1024);
            actor.SetProjection(projection);
            other.SetProjection(projection);

            Check(actor.TryMoveTo(new Vector2(220, 820)) && other.TryMoveTo(new Vector2(1700, 820)), "Both actors walk independently");
            await ToSignal(GetTree().CreateTimer(0.25), SceneTreeTimer.SignalName.Timeout);
            if (!IsInsideTree()) return;
            var interruptedPosition = actor.Position;
            Check(actor.PlayClip(ActionId, Orientation.Right, AnimationPriority.Action, ClipFallback.Refuse) == ClipRequestResult.Played,
                "Action interrupts the first actor");
            Check(player.CurrentAnimation == ActionResource && rig.Scale.X > 0, "Action plays in its requested orientation");
            Check(otherPlayer.CurrentAnimation == "walk" && otherRig.Scale.X > 0, "Second actor continues walking");
            Check(!actor.TryMoveTo(new Vector2(900, 820)), "Action blocks a new movement target");
            Check(actor.PlayClip("missing", Orientation.Right, AnimationPriority.Cinematic, ClipFallback.Refuse) == ClipRequestResult.Unavailable
                && player.CurrentAnimation == ActionResource, "Missing required clip leaves the action intact");

            await ToSignal(GetTree().CreateTimer(action.Length + 0.25), SceneTreeTimer.SignalName.Timeout);
            if (!IsInsideTree()) return;
            Check(player.CurrentAnimation == "idle" && rig.Scale.X < 0 && actor.Position.IsEqualApprox(interruptedPosition),
                "Action finishes in stable orientation without resuming the interrupted walk");

            Check(actor.PlayClip(ActionId, Orientation.Right, AnimationPriority.Action, ClipFallback.Refuse) == ClipRequestResult.Played,
                "Action can be requested again");
            actor.CancelPlayback();
            Check(player.CurrentAnimation == "idle" && rig.Scale.X < 0, "Explicit cancellation restores the stable idle");

            Check(actor.PlayClip(ActionId, Orientation.Right, AnimationPriority.Action, ClipFallback.Refuse) == ClipRequestResult.Played,
                "Action starts before tree exit");
            RemoveChild(actor);
            AddChild(actor);
            Check(player.CurrentAnimation == "idle" && rig.Scale.X < 0, "Tree re-entry restores idle");
            Check(actor.PlayClip(ActionId, Orientation.Right, AnimationPriority.Action, ClipFallback.Refuse) == ClipRequestResult.Played,
                "Action can start after tree re-entry");

            await ToSignal(GetTree().CreateTimer(action.Length + 0.25), SceneTreeTimer.SignalName.Timeout);
            if (!IsInsideTree()) return;
            Check(player.CurrentAnimation == "idle" && rig.Scale.X < 0 && actor.Position.IsEqualApprox(interruptedPosition),
                "Finish after re-entry restores idle without moving the actor");
            Check(otherPlayer.CurrentAnimation == "idle" && Mathf.IsEqualApprox(other.Position.X, 1700), "Second actor reaches its own target");
            GD.Print("AnimationPlaybackDemo: OK (15 checks)");
        }
        catch (Exception exception)
        {
            GD.PushError($"AnimationPlaybackDemo: {exception.Message}");
        }
    }

    private static void Check(bool condition, string scenario)
    {
        if (!condition)
            throw new InvalidOperationException($"FAILED: {scenario}");
        GD.Print($"OK: {scenario}");
    }
}
