using System;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace TellerAssistant
{
    internal enum LanguageMode { Auto, Chinese, English }

    // The selected game locale can be missing during startup and while changing languages.
    // Read the existing handle on Unity's main thread. Never start a localization request
    // or block an unfinished request, and never set the game's own locale.
    internal static class HudLanguage
    {
        internal static LanguageMode Mode { get; private set; }
        internal static bool English { get; private set; }
        static bool autoEnglish;
        static double nextRead;
        internal static string T(string zh, string en) => English ? en : zh;
        internal static string Code => Mode==LanguageMode.Auto ? "auto" : Mode==LanguageMode.English ? "en" : "zh";
        internal static LanguageMode Parse(string value)
        {
            switch ((value??"").Trim().ToLowerInvariant())
            {
                case "zh": return LanguageMode.Chinese;
                case "en": return LanguageMode.English;
                default: return LanguageMode.Auto;
            }
        }
        internal static void Initialize(string value, bool fallbackEnglish)
        {
            autoEnglish=fallbackEnglish;
            nextRead=0;
            Select(Parse(value));
        }
        internal static void Select(LanguageMode choice)
        {
            Mode=choice;
            English=Mode==LanguageMode.Auto ? autoEnglish : Mode==LanguageMode.English;
            if(Mode==LanguageMode.Auto) nextRead=0;
        }
        internal static bool Observe(string code)
        {
            if(string.IsNullOrWhiteSpace(code)) return false;
            string primary=code.Trim().Split('-', '_')[0];
            if(primary.Length<2 || primary.Length>3) return false;
            foreach(char c in primary)
                if(!((c>='a' && c<='z') || (c>='A' && c<='Z'))) return false;
            autoEnglish=!primary.Equals("zh",StringComparison.OrdinalIgnoreCase);
            if(Mode!=LanguageMode.Auto || English==autoEnglish) return false;
            English=autoEnglish;
            return true;
        }
        internal static bool Poll(double now)
        {
            if(Mode!=LanguageMode.Auto || now<nextRead) return false;
            nextRead=now+0.5;
            try { return Observe(ReadGameLocale()); }
            catch(Exception ex) { Assistant.Warn("locale",ex); return false; }
        }
        static string ReadGameLocale()
        {
            var settings=LocalizationSettings.s_Instance;
            if(settings==null || settings.IsChangingSelectedLocale) return null;
            var op=settings.m_SelectedLocaleAsync;
            if(op==null || !op.IsValid() || !op.IsDone || op.Status!=AsyncOperationStatus.Succeeded) return null;
            var locale=op.Result;
            return locale==null ? null : locale.Identifier?.Code;
        }
    }
}
