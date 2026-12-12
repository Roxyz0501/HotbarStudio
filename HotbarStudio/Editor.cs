namespace HotbarStudio;

public readonly record struct Bar(bool Pvp, int Job, bool Cross, int Number)
{
    public int Index => (Cross ? 10 : 0) + Number - 1;
    public int Count => Cross ? 16 : 12;
    public void Validate() { if (Job < 0 || Job > 42 || Number < 1 || Number > (Cross ? 8 : 10)) throw new InvalidOperationException("Invalid"); }
}
public readonly record struct Slot(byte Type, uint Id)
{
    public static Slot Empty => default;
    public bool IsEmpty => Type == 0;
}
public sealed record Change(Bar Bar, Slot[] Before, Slot[] After);

// Managed staging only. No native pointers survive a read. Before values are optimistic concurrency guards.
public sealed class Editor
{
    private readonly Dictionary<Bar, Slot[]> original = [];
    private readonly Dictionary<Bar, Slot[]> staged = [];
    // Published arrays are immutable. A preview and an undo snapshot can share them until an edit replaces a bar.
    private readonly Stack<Dictionary<Bar, Slot[]>> undo = new();
    private readonly HashSet<Bar> dirty = [];
    public int ChangeCount => dirty.Count;
    // Conservative for the current editing session, including undo. Cross-mode IDs must not be reinterpreted by commands.
    public bool RequiresLocalWrites { get; private set; }
    public IEnumerable<Bar> Bars => original.Keys;
    public IReadOnlyList<Change> Guards => original.Select(p => new Change(p.Key, (Slot[])p.Value.Clone(), (Slot[])p.Value.Clone())).ToArray();
    public IReadOnlyList<Change> Changes => staged.Keys.Where(dirty.Contains).Select(Snapshot).ToArray();
    private Change Snapshot(Bar bar) => new(bar, (Slot[])original[bar].Clone(), (Slot[])staged[bar].Clone());

    // Check all loaded bars once, including unchanged sources. Only edited bars belong in the journal.
    internal Change[] Prepare(out IReadOnlyList<Change> changes)
    {
        var checks = new Change[staged.Count];
        var edits = new List<Change>(ChangeCount);
        int i = 0;
        foreach (var bar in staged.Keys)
        {
            var check = Snapshot(bar);
            checks[i++] = check;
            if (dirty.Contains(bar)) edits.Add(check);
        }
        changes = edits;
        return checks;
    }
    public void Load(Bar bar, Slot[] slots)
    {
        bar.Validate();
        if (slots.Length != bar.Count) throw new InvalidOperationException("Invalid");
        if (original.ContainsKey(bar)) return;
        if (original.Count >= 128) throw new InvalidOperationException("Limit");
        original[bar] = staged[bar] = (Slot[])slots.Clone();
    }
    internal bool Loaded(Bar bar) => staged.ContainsKey(bar);
    internal ReadOnlySpan<Slot> Preview(Bar bar, out ReadOnlySpan<Slot> before)
    {
        before = original[bar];
        return staged[bar];
    }
    private void Set(Bar bar, Slot[] slots)
    {
        staged[bar] = slots;
        if (slots.AsSpan().SequenceEqual(original[bar])) dirty.Remove(bar);
        else dirty.Add(bar);
    }
    public Slot[] View(Bar bar) => (Slot[])staged[bar].Clone();
    public bool Changed(Bar bar, int slot) => staged[bar][slot] != original[bar][slot];
    public void Restore(Bar bar, Slot[] value)
    {
        if (!original.ContainsKey(bar) || value.Length != bar.Count) throw new InvalidOperationException("Invalid");
        Set(bar, (Slot[])value.Clone());
        RequiresLocalWrites = true;
    }
    public void Transfer(Bar source, int sourceSlot, Bar target, int targetSlot, bool move)
    {
        source.Validate(); target.Validate();
        if (!staged.ContainsKey(source) || !staged.ContainsKey(target)) throw new InvalidOperationException("Invalid");
        bool whole = sourceSlot == -1 && targetSlot == -1;
        if (whole && source.Cross != target.Cross) throw new InvalidOperationException("SizeMismatch");
        if (!whole && (sourceSlot < 0 || sourceSlot >= source.Count || targetSlot < 0 || targetSlot >= target.Count)) throw new InvalidOperationException("Invalid");
        if (source == target && (whole || sourceSlot == targetSlot)) return;
        if (undo.Count >= 100) throw new InvalidOperationException("Limit");
        undo.Push(new(staged));
        if (source.Pvp != target.Pvp) RequiresLocalWrites = true;
        if (whole)
        {
            Set(target, staged[source]);
            if (move) Set(source, new Slot[source.Count]);
        }
        else
        {
            var destination = View(target);
            destination[targetSlot] = staged[source][sourceSlot];
            if (move && source == target) destination[sourceSlot] = Slot.Empty;
            Set(target, destination);
            if (move && source != target)
            {
                var cleared = View(source);
                cleared[sourceSlot] = Slot.Empty;
                Set(source, cleared);
            }
        }
    }
    public void Undo()
    {
        if (!undo.TryPop(out var snapshot)) return;
        foreach (var (bar, slots) in snapshot)
            if (!ReferenceEquals(staged[bar], slots)) Set(bar, slots);
    }
    public void Reset() { original.Clear(); staged.Clear(); dirty.Clear(); undo.Clear(); RequiresLocalWrites = false; }
}
