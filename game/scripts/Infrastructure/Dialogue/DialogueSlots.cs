#nullable enable
using System;
using System.IO;
using System.Text.Json;
using ManiacMansionReimagined.Core.Dialogue;

namespace ManiacMansionReimagined.Infrastructure.Dialogue;

public sealed class DialogueSlots(string directory)
{
    public NpcMemory Memory { get; private set; } = new();
    public int? Active { get; private set; }
    private string FileName(int slot) => slot is >= 1 and <= 3
        ? Path.Combine(directory, $"dialogue-{slot}.json") : throw new ArgumentOutOfRangeException(nameof(slot));

    public void NewGame()
    {
        Active = null;
        Memory = new();
    }

    internal void RestoreGame(NpcMemory memory)
    {
        Active = null;
        Memory = memory;
    }

    public bool Load(int slot)
    {
        var path = FileName(slot);
        if (slot == 1 && !File.Exists(path)) path = Path.Combine(directory, "npc-pilot-memory.json");
        try
        {
            var entries = JsonSerializer.Deserialize<MemoryEntry[]>(File.ReadAllText(path));
            if (entries == null) return false;
            Memory = NpcMemory.Restore(entries);
            Active = slot;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        { return false; }
    }

    public bool Save(int slot)
    {
        var path = FileName(slot);
        try
        {
            File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(Memory.Snapshot()));
            File.Move(path + ".tmp", path, true);
            Active = slot;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { return false; }
    }
}
