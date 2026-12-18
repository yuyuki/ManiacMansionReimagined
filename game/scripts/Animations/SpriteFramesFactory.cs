#nullable enable
using Godot;
using System.Collections.Generic;

namespace ManiacMansionReimagined.Animations;

internal static class SpriteFramesFactory
{
	public const string Walk = "walk";

	public static SpriteFrames? CreateWalk(Texture2D sheet, Vector2I grid, float fps, bool removeWhite)
	{
		var width = sheet.GetWidth();
		var height = sheet.GetHeight();
		if (grid.X <= 0 || grid.Y <= 0 || width <= 0 || height <= 0
			|| width % grid.X != 0 || height % grid.Y != 0 || !float.IsFinite(fps) || fps <= 0)
		{
			GD.PushError($"Invalid walk grid {grid} or frame rate {fps} for {sheet.ResourcePath} ({width}x{height}).");
			return null;
		}

		if (removeWhite)
		{
			using var image = sheet.GetImage();
			if (image == null || image.IsEmpty() || (image.IsCompressed() && image.Decompress() != Error.Ok))
			{
				GD.PushError($"Cannot read walk sheet {sheet.ResourcePath}.");
				return null;
			}

			ClearWhiteBackdrop(image);
			sheet = ImageTexture.CreateFromImage(image);
		}

		var frames = new SpriteFrames();
		frames.AddAnimation(Walk);
		frames.SetAnimationSpeed(Walk, fps);
		frames.SetAnimationLoopMode(Walk, SpriteFrames.LoopMode.Linear);
		var cell = new Vector2(width / grid.X, height / grid.Y);
		for (var row = 0; row < grid.Y; row++)
		{
			for (var column = 0; column < grid.X; column++)
			{
				frames.AddFrame(Walk, new AtlasTexture
				{
					Atlas = sheet,
					Region = new Rect2(new Vector2(column * cell.X, row * cell.Y), cell),
					FilterClip = true
				});
			}
		}
		return frames;
	}

	// The supplied JPEG has no alpha. Remove only near-white pixels connected
	// to the outer background so the shirt and eyes keep their highlights.
	private static void ClearWhiteBackdrop(Image image)
	{
		if (image.HasMipmaps())
			image.ClearMipmaps();
		image.Convert(Image.Format.Rgba8);
		var width = image.GetWidth();
		var height = image.GetHeight();
		var pixels = image.GetData();
		var pending = new Queue<int>();

		void Visit(int index)
		{
			var offset = index * 4;
			if (pixels[offset + 3] == 0 || pixels[offset] < 230
				|| pixels[offset + 1] < 230 || pixels[offset + 2] < 230)
				return;

			pixels[offset + 3] = 0;
			pending.Enqueue(index);
		}

		Visit(0);
		while (pending.TryDequeue(out var index))
		{
			if (index % width > 0) Visit(index - 1);
			if (index % width < width - 1) Visit(index + 1);
			if (index >= width) Visit(index - width);
			if (index < (height - 1) * width) Visit(index + width);
		}

		image.SetData(width, height, false, Image.Format.Rgba8, pixels);
		image.FixAlphaEdges();
	}
}
