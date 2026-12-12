using static TellerAssistant.HudLanguage;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace TellerAssistant
{
    // Use the IMGUI subset retained by the game's IL2CPP build.
    internal static class Panel
    {
        static int Width => English ? 396 : 332;
        const int Header = 42, RowHeight = 23, ToggleHeight = 38;
        static readonly Color Ink = Rgb(0x133C32), Paper = Rgb(0xFFF6DE),
            Light = Rgb(0xEDE6CE), Gold = Rgb(0xE1B769), Quiet = Rgb(0x54665B),
            Red = Rgb(0xA23423), Good = Rgb(0x126044), Soft = Rgb(0xC7DCD1);
        static readonly string[] Keys = { "F1", "F2", "F3", "F4", "F5" };
        static readonly string[] TasksZh = { "证件", "点钞", "配钞", "验钞", "全检" };
        static readonly string[] OptionsZh = { "证件检查", "点钞", "配钞", "验钞", "面板靠右" };
        static readonly string[] TasksEn = { "Docs", "Cash", "Pay", "Scan", "All" };
        static readonly string[] OptionsEn = { "Check documents", "Count cash", "Preview payout", "Check banknotes", "Panel on right" };
        static string[] Tasks => English ? TasksEn : TasksZh;
        static string[] Options => English ? OptionsEn : OptionsZh;
        static bool lastEnglish;
        static readonly List<(string Text, string Tag, Color Tint)> Rows =
            new List<(string, string, Color)>();
        static (string, string, string, string, string, string) last;
        static GUIStyle text, block;
        static Font font;
        static float scale, left, top;
        static int first, pressed = -1;

        static Color Rgb(int n) => new Color((n >> 16) / 255f, ((n >> 8) & 255) / 255f, (n & 255) / 255f, 1f);
        static float Px(float x) => (float)Math.Round(x * scale);
        static Rect Box(float x, float y, float w, float h) =>
            new Rect(left + Px(x), top + Px(y), Px(x + w) - Px(x), Px(y + h) - Px(y));

        static void PrepareStyles()
        {
            if (text != null) return;
            foreach (var family in new[] { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "SimSun", "Noto Sans CJK SC" })
            {
                try
                {
                    var candidate = Font.CreateDynamicFontFromOSFont(family, 16);
                    if (candidate != null && candidate.HasCharacter('柜'))
                    {
                        font = candidate;
                        font.hideFlags = HideFlags.HideAndDontSave;
                        break;
                    }
                    if (candidate != null) UnityEngine.Object.Destroy(candidate);
                }
                catch (Exception) { /* Optional Windows font. Try the next available family. */ }
            }
            block = new GUIStyle();
            block.normal.background = Texture2D.whiteTexture;
            text = new GUIStyle { alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip,
                font = font != null ? font : GUI.skin.font, wordWrap = false, richText = false };
        }

        static void Fill(float x, float y, float w, float h, Color tint)
        {
            GUI.color = tint;
            GUI.Label(Box(x, y, w, h), "", block);
        }

        static void Print(float x, float y, float w, float h, string value, Color tint,
            int size = 14, bool bold = false, TextAnchor align = TextAnchor.MiddleLeft)
        {
            GUI.color = Color.white;
            text.normal.textColor = tint;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.fontSize = Math.Max(1, (int)Px(size));
            text.alignment = align;
            GUI.Label(Box(x, y, w, h), value, text);
        }

        static Color Tone(string s, Color normal)
        {
            if (s.StartsWith("+") || s.StartsWith("✓") || s.Contains("无异常")) return Good;
            if (s.StartsWith("!") || s.StartsWith("×") || s.StartsWith("！") ||
                s.Contains("不一致") || s.Contains("过期") || s.Contains("异常") ||
                s.Contains("有误") || s.Contains("缺少")) return Red;
            return normal;
        }

        // Line budgets account for the wider Chinese glyphs. Reflow only when data changes.
        static void Add(string value, string tag, Color tint)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            int limit = English ? (tag == null ? 46 : 39) : (tag == null ? 38 : 32);
            foreach (var raw in value.Split('\n'))
            {
                string s = raw.Trim();
                var color = Tone(s, tint);
                int start = 0;
                while (start < s.Length)
                {
                    int end = start;
                    float total = 0;
                    while (end < s.Length)
                    {
                        char c = s[end];
                        total += c > 127 || c == 'W' || c == 'M' ? 2f : (c == ' ' ? .7f : 1.24f);
                        if (total > limit) break;
                        end++;
                    }
                    if (end < s.Length && char.IsHighSurrogate(s[end - 1])) end--;
                    if (end < s.Length && !char.IsWhiteSpace(s[end]) && s[end] < 128)
                    {
                        int space = s.LastIndexOf(' ', end - 1, end - start);
                        if (space > start && space - start >= (end - start) / 2) end = space;
                    }
                    Rows.Add((s.Substring(start, end - start), tag, color));
                    if (tag != null) tag = "";
                    start = end;
                    while (start < s.Length && char.IsWhiteSpace(s[start])) start++;
                }
            }
        }

        internal static void Draw(string headline, string cash, string plan, string notes,
            string checks, string footer, bool settings, bool[] flags)
        {
            var ev = Event.current;
            if (ev == null || flags == null || flags.Length < 5) return;
            var kind = ev.type;
            if (kind != EventType.Repaint && kind != EventType.ScrollWheel &&
                kind != EventType.MouseDown && kind != EventType.MouseUp) return;
            int sw = Screen.width, sh = Screen.height;
            if (sw < 160 || sh < 120) return;
            float dpi = Screen.dpi;
            float target = Math.Max(sh / 1080f, Math.Min(1.5f, dpi / 112f));
            scale = Math.Min(Math.Max(.87f, target), Math.Min(sw / (Width + 24f), sh / 650f));
            left = flags[4] ? sw - Px(Width + 12) : Px(12);
            top = Px(12);

            var input = (headline, cash, plan, notes, checks, footer);
            if (!settings && (lastEnglish != English || !last.Equals(input)))
            {
                if (lastEnglish != English || headline != last.Item1) first = 0;
                lastEnglish = English;
                last = input;
                Rows.Clear();
                Add(headline, null, Ink);
                Add(cash, T("点钞", "Cash"), Ink);
                Add(plan, T("配钞", "Pay"), Ink);
                Add(notes, T("验钞", "Notes"), Ink);
                Add(checks, T("核对", "Docs"), Ink);
                Add(footer, null, Quiet);
            }
            int capacity = Math.Max(1, (int)((sh * .8f / scale - Header - 58) / RowHeight));
            int count = Math.Min(capacity, Rows.Count);
            first = Math.Max(0, Math.Min(first, Rows.Count - count));
            int height = Header + 12 + (settings ? ToggleHeight * 6 : RowHeight * count + 32);
            bool inside = Box(0, 0, Width, height).Contains(ev.mousePosition);
            if (!settings) pressed = -1;
            if (kind == EventType.ScrollWheel && !settings && inside && Rows.Count > capacity)
            {
                first = Math.Max(0, Math.Min(first + Math.Sign(ev.delta.y) * 2, Rows.Count - count));
                ev.Use();
                return;
            }
            if (kind != EventType.Repaint)
            {
                if (!settings || ev.button != 0) return;
                int hovered = -1;
                for (int i = 0; i < Options.Length; i++)
                    if (ToggleBox(i).Contains(ev.mousePosition)) hovered = i;
                for (int i = 0; i < 3; i++)
                    if (LanguageBox(i).Contains(ev.mousePosition)) hovered = Options.Length + i;
                if (kind == EventType.MouseDown) pressed = hovered;
                if (kind == EventType.MouseUp)
                {
                    if (hovered >= 0 && hovered == pressed)
                    {
                        if (hovered < Options.Length) flags[hovered] = !flags[hovered];
                        else HudLanguage.Select((LanguageMode)(hovered - Options.Length));
                    }
                    pressed = -1;
                }
                if (inside) ev.Use();
                return;
            }
            PrepareStyles();
            Color color = GUI.color, bg = GUI.backgroundColor, fg = GUI.contentColor;
            try
            {
                GUI.backgroundColor = GUI.contentColor = Color.white;
                if (!settings) foreach (var mark in Markers.Positions)
                {
                    float x=(mark.point.x-left)/scale+5, y=(mark.point.y-top)/scale-22;
                    Fill(x,y,22,22,Red);
                    Print(x,y,22,22,mark.label,Paper,15,true,TextAnchor.MiddleCenter);
                }
                Fill(2, 3, Width, height, new Color(.02f, .08f, .06f, .3f));
                Fill(0, 0, Width, height, Ink);
                Fill(1, Header, Width - 2, height - Header - 1, Paper);
                Fill(12, 11, 3, 19, Gold);
                Print(24, 0, English ? 168 : 120, Header, settings ? T("助手设置", "Settings") : T("柜员助手", "Teller Assistant"), Paper, 17, true);
                Print(English ? 192 : 144, 0, Width - (English ? 206 : 158), Header,
                    settings ? T("F8  返回    F9  隐藏", "F8  Back    F9  Hide") : T("F8  设置    F9  隐藏", "F8  Settings    F9  Hide"),
                    Soft, 13, false, TextAnchor.MiddleRight);
                if (settings) DrawOptions(flags, ev.mousePosition);
                else DrawRows(height, count);
            }
            finally { GUI.color = color; GUI.backgroundColor = bg; GUI.contentColor = fg; }
        }

        static Rect ToggleBox(int i) => Box(6, Header + 6 + i * ToggleHeight, Width - 12, ToggleHeight);
        static float LanguageWidth => (Width - 28f) / 3;
        static float LanguageY => Header + 6 + Options.Length * ToggleHeight;
        static Rect LanguageBox(int i) => Box(10 + i * LanguageWidth, LanguageY + 3, LanguageWidth - 4, ToggleHeight - 6);
        static void DrawOptions(bool[] flags, Vector2 mouse)
        {
            for (int i = 0; i < Options.Length; i++)
            {
                float y = Header + 6 + i * ToggleHeight;
                if (ToggleBox(i).Contains(mouse)) Fill(6, y, Width - 12, ToggleHeight, Light);
                Print(16, y, Width - 150, ToggleHeight, Options[i], Ink, 15);
                Print(Width - 125, y, 53, ToggleHeight, flags[i] ? T("开启", "On") : T("关闭", "Off"), flags[i] ? Good : Quiet, 13);
                Fill(Width - 63, y + 9, 44, 20, flags[i] ? Good : Quiet);
                Fill(Width - (flags[i] ? 38 : 60), y + 12, 16, 14, flags[i] ? Gold : Paper);
            }
            for (int i = 0; i < 3; i++)
            {
                float x = 10 + i * LanguageWidth, y = LanguageY + 3, w = LanguageWidth - 4;
                bool selected = (int)HudLanguage.Mode == i;
                string label = i == 0 ? T("跟随游戏", "Follow game") : i == 1 ? (font == null ? "Chinese" : "简体中文") : "English";
                Fill(x, y, w, ToggleHeight - 6, selected ? Ink : (LanguageBox(i).Contains(mouse) ? Gold : Light));
                Print(x, y, w, ToggleHeight - 6, label, selected ? Paper : Ink, 13, selected, TextAnchor.MiddleCenter);
            }
        }

        static void DrawRows(int height, int count)
        {
            for (int i = 0; i < count; i++)
            {
                var row = Rows[first + i];
                float y = Header + 6 + i * RowHeight;
                if (!string.IsNullOrEmpty(row.Tag))
                    Print(14, y, English ? 46 : 38, RowHeight, row.Tag, Quiet, 13);
                int x = row.Tag == null ? 14 : (English ? 65 : 57);
                Print(x, y, Width - x - 12, RowHeight, row.Text, row.Tint, 14,
                    row.Tag == T("点钞", "Cash") || (first + i == 0 && row.Tag == null));
            }
            if (Rows.Count > count)
            {
                float step = (float)RowHeight * count / Rows.Count;
                Fill(Width - 6, Header + 6 + first * step, 3, count * step, Gold);
            }
            Fill(1, height - 33, Width - 2, 32, Light);
            for (int i = 0; i < Keys.Length; i++)
            {
                int unit = (Width - 12) / 5;
                int x = 12 + unit * i;
                Print(x, height - 33, 22, 32, Keys[i], Good, 12, true);
                Print(x + 22, height - 33, unit - 24, 32, Tasks[i], Ink, 13);
            }
        }
    }
}
