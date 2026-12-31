using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dalamud.Bindings.ImGui;
using HotbarStudio;
using Roxyz0501.Dalamud.CommonUi;

internal static unsafe class CommandTabChecks
{
    private static string? clipboard;
    private static int copies;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void Capture(void* userData, byte* text)
    {
        clipboard = Marshal.PtrToStringUTF8((nint)text);
        copies++;
    }

    // Locate the single button below the tab strip in the command table.
    // The translated Copy heading changes its horizontal position.
    private static Vector2 CopyButtonCenter()
    {
        var data = ImGui.GetDrawData();
        uint color = ImGui.GetColorU32(ImGuiCol.Button);
        Vector2 min = new(float.MaxValue), max = new(float.MinValue);
        for (int n = 0; n < data.CmdListsCount; n++)
        {
            var list = new ImDrawListPtr(data.CmdLists[n]);
            for (int i = 0; i < list.VtxBuffer.Size; i++)
            {
                var v = list.VtxBuffer[i];
                if (v.Col != color || v.Pos.Y < 135 || v.Pos.X < 1000) continue;
                min = Vector2.Min(min, v.Pos);
                max = Vector2.Max(max, v.Pos);
            }
        }
        if (min.X >= max.X || min.Y >= max.Y) throw new Exception("Copy button missing");
        return (min + max) / 2;
    }

    internal static void Run(Action frame, Action draw, ConfigurationStore settings, FakeGame game,
        Action<bool, string> check, Action<string> render)
    {
        var io = ImGui.GetIO();
        var original = io.SetClipboardTextFn;
        var initial = (game.Reads, game.Writes, game.Sent, game.CommandRequests);
        void Click(float x, float y)
        {
            io.AddMousePosEvent(x, y); frame();
            io.AddMouseButtonEvent(0, true); frame();
            io.AddMouseButtonEvent(0, false); frame();
            io.AddMousePosEvent(10, 10); frame(); frame();
        }
        string RenderText()
        {
            clipboard = null;
            ImGui.NewFrame();
            ImGui.LogToClipboard();
            draw();
            ImGui.LogFinish();
            ImGui.Render();
            return clipboard ?? "";
        }
        try
        {
            // Intercept ImGui's clipboard callback in this headless context only.
            io.SetClipboardTextFn = (delegate* unmanaged[Cdecl]<void*, byte*, void>)&Capture;
            var descriptions = new Dictionary<string, string>
            {
                ["ja"] = "Hotbar Studioのウィンドウを開きます。",
                ["en"] = "Open the Hotbar Studio window.",
                ["de"] = "Öffnet das Fenster von Hotbar Studio.",
                ["fr"] = "Ouvre la fenêtre de Hotbar Studio.",
                ["ko"] = "Hotbar Studio 창을 엽니다.",
                ["zh-Hans"] = "打开 Hotbar Studio 窗口。",
                ["zh-Hant"] = "開啟 Hotbar Studio 視窗。"
            };
            Click(225, 103);
            foreach (string code in Loc.Codes)
            {
                settings.Edit(c => c.Language = code);
                frame(); frame(); frame();
                render("commands-" + code);
                string labels = RenderText();
                string[] lines = labels.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                check(lines.Length == 5, "One command row and trailing tabs " + code);
                check(lines[1] == string.Join(' ', Loc.Get(code, "Editor"), Loc.Get(code, "History"), Loc.Get(code, "Settings"), StandardPluginCommands.Title(code)), "Commands after Settings " + code);
                check(lines[^1] == Loc.Get(code, "Language") + " " + Loc.Get(code, "Support"), "No dependency tab " + code);
                check(lines[2].Count(c => c == '|') == 4, "Three columns without subcommands " + code);
                check(lines[3].StartsWith("| /hotbarstudio | " + descriptions[code] + " |", StringComparison.Ordinal), "One localized command " + code);
            }
            // A focused button opens a tooltip that ends ImGui's text log. Click after all log checks.
            foreach (string code in Loc.Codes)
            {
                settings.Edit(c => c.Language = code);
                frame(); frame(); frame();
                var button = CopyButtonCenter();
                int prior = copies;
                Click(button.X, button.Y);
                check(copies == prior + 1 && clipboard == "/hotbarstudio", "Exact command copied once " + code);
            }
            settings.Edit(c => c.Language = "ja"); frame(); frame();
            Click(88, 103);
            check(initial == (game.Reads, game.Writes, game.Sent, game.CommandRequests), "Command help leaves game untouched");
        }
        finally { io.SetClipboardTextFn = original; }
    }
}
