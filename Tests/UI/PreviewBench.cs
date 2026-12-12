using System.Diagnostics;
using System.Reflection;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Textures;
using Dalamud.Interface.Textures.TextureWraps;
using Dalamud.Plugin.Services;
using HotbarStudio;

internal static class PreviewBench
{
    internal static void Run(Plugin plugin, Editor editor, FakeGame game, Action<string, object?> set)
    {
        var draw = typeof(Plugin).GetMethod("Draw", BindingFlags.NonPublic | BindingFlags.Instance)!.CreateDelegate<Action>(plugin);
        var reset = typeof(Plugin).GetMethod("Reset", BindingFlags.NonPublic | BindingFlags.Instance)!.CreateDelegate<Action>(plugin);
        void Frame() { ImGui.NewFrame(); draw(); ImGui.Render(); }
        set("textures", DispatchProxy.Create<ITextureProvider, PreviewTexture>());
        foreach (bool icons in new[] { false, true })
        foreach (bool cross in new[] { false, true })
        {
            reset();
            game.Icons = icons;
            var a = new Bar(false, 19, cross, 1);
            var b = new Bar(false, 0, cross, 2);
            set("source", a); set("target", b);
            set("selected", cross ? Enumerable.Range(1, 8).ToHashSet() : new HashSet<int>());
            int initial = game.Reads;
            Frame();
            int first = game.Reads - initial;
            if (first != (cross ? 9 : 2)) throw new Exception("Cold reads");
            if (cross)
                for (int i = 1; i <= 8; i++) editor.Transfer(a, -1, b with { Number = i }, -1, false);
            if (editor.Changes.Count != (cross ? 8 : 0)) throw new Exception("Staging");
            int reads = game.Reads, names = game.Descriptions;
            for (int i = 0; i < 60; i++) Frame();
            PreviewTexture.Lookups = PreviewTexture.Wraps = PreviewTexture.Handles = 0;
            Measure($"{(cross ? "cross160" : "normal24")} icons={icons}", Frame, 500);
            Console.WriteLine($"cold={first} extra={game.Reads - reads} names={game.Descriptions - names} writes={game.Writes} lookups={PreviewTexture.Lookups / 2500d} wraps={PreviewTexture.Wraps / 2500d} handles={PreviewTexture.Handles / 2500d} vertices={ImGui.GetDrawData().TotalVtxCount}");
            if (reads != game.Reads || names != game.Descriptions || game.Writes != 0 ||
                (icons && PreviewTexture.Handles != (cross ? 160 : 24) * 2500)) throw new Exception("Preview metrics");
        }
        reset();
        var source = new Bar(false, 1, false, 1);
        var target = new Bar(false, 2, false, 1);
        for (int i = 0; i < 128; i++)
        {
            var bar = new Bar(false, i / 10 + 1, false, i % 10 + 1);
            editor.Load(bar, game.Read(bar));
        }
        void Edit() { editor.Transfer(source, 0, target, 1, true); editor.Undo(); }
        for (int i = 0; i < 60; i++) Edit();
        Measure("move+undo/128", Edit, 1000);
    }

    private static void Measure(string label, Action run, int iterations)
    {
        var bytes = new long[5]; var us = new double[5];
        for (int trial = 0; trial < 5; trial++)
        {
            long t = Stopwatch.GetTimestamp(), b = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < iterations; i++) run();
            bytes[trial] = (GC.GetAllocatedBytesForCurrentThread() - b) / iterations;
            us[trial] = Stopwatch.GetElapsedTime(t).TotalMicroseconds / iterations;
        }
        Array.Sort(bytes); Array.Sort(us);
        Console.WriteLine($"{label}: {bytes[2]} B/op {us[2]:F2} us/op");
    }
}

// Count provider calls separately. DispatchProxy overhead is included in the synthetic icon cases.
public class PreviewTexture : DispatchProxy
{
    public static long Lookups, Wraps, Handles;
    public static bool Loading;
    private static readonly ISharedImmediateTexture Shared = Create<ISharedImmediateTexture, PreviewTexture>();
    private static readonly IDalamudTextureWrap Wrap = Create<IDalamudTextureWrap, PreviewTexture>();
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        switch (method!.Name)
        {
            case "GetFromGameIcon": Lookups++; return Shared;
            case "GetWrapOrDefault": Wraps++; return Loading ? null : Wrap;
            case "get_Handle": Handles++; return new ImTextureID(1);
            default: throw new NotSupportedException(method.Name);
        }
    }
}
