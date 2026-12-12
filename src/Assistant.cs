using static TellerAssistant.HudLanguage;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using MelonLoader;
using UnityEngine;
using UnityEngine.InputSystem;

[assembly: MelonInfo(typeof(TellerAssistant.Assistant),"Teller's Duty Assistant","0.1.7","Codex")]
[assembly: MelonGame("Hiscory","Teller's Duty")]
namespace TellerAssistant
{
    public sealed class Assistant : MelonMod
    {
        static readonly HashSet<string> logged = new HashSet<string>();
        internal static void Warn(string key, Exception e)
        {
            if(logged.Add(key)) MelonLogger.Warning(key+" · "+e.GetType().Name);
        }
        bool visible=true, settings=false, active;
        readonly bool[] flags={ true,true,true,true,false };
        readonly Payout payout=new Payout();
        (long slip, int kind, long customer) current, previous;
        long lastCard;
        Desk.BookState lastBook;
        int view=5, lastTotal=-1;
        double next, until, boot, cachedUntil, planUntil, idleUntil;
        string file, languageFile, optionState, headline, amount, plan, notes, checks, footer, planResult, lastChecks;
        static double Now => Environment.TickCount64/1000d;
        string Options() => string.Concat(flags.Select(b=>b?"1":"0"));
        public override void OnInitializeMelon()
        {
            boot=Now+12;
            try
            {
                file=Path.Combine(MelonLoader.Utils.MelonEnvironment.UserDataDirectory,"TellerAssistant.ini");
                string s=File.Exists(file)? File.ReadAllText(file).Trim() : "";
                if(s.Length==5 && s.All(c=>c=='0'||c=='1')) for(int i=0;i<5;i++) flags[i]=s[i]=='1';
            }
            catch(Exception e) {Warn("settings",e);}
            optionState=Options();
            string preference=null;
            try
            {
                languageFile=Path.Combine(MelonLoader.Utils.MelonEnvironment.UserDataDirectory,"TellerAssistant.language.ini");
                if(File.Exists(languageFile)) preference=File.ReadAllText(languageFile);
            }
            catch(Exception e) {Warn("language settings",e);}
            HudLanguage.Initialize(preference,System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName!="zh");
            LoggerInstance.Msg("Ready | Windows x64 | F1-F5, F8, F9 | HUD "+Code+" | no automatic approvals.");
        }
        void RefreshLanguage()
        {
            payout.Cancel();
            cachedUntil=planUntil=idleUntil=until=next=0;
            lastChecks=headline=null;
            amount=plan=notes=checks=footer="";
            Markers.Positions.Clear();
        }
        static bool Pressed(UnityEngine.InputSystem.Controls.KeyControl k) => k!=null && k.wasPressedThisFrame;
        public override void OnUpdate()
        {
            int command=0;
            double now=Now;
            if(Poll(now)) RefreshLanguage();
            try
            {
                var k=Keyboard.current;
                bool focused=Application.isFocused;
                if((!focused || k==null) && payout.Pending) { payout.Cancel(); planUntil=0; until=0; }
                if(k!=null && focused)
                {
                    if(Pressed(k.f9Key)) { visible=!visible; settings=false; boot=now+4; next=0; }
                    else if(Pressed(k.f8Key)) { settings=!settings; visible=true; boot=now+5; next=0; until=0; }
                    else command=Pressed(k.f1Key)?1:Pressed(k.f2Key)?2:Pressed(k.f3Key)?3:Pressed(k.f4Key)?4:Pressed(k.f5Key)?5:0;
                }
            }
            catch(Exception e) {payout.Cancel(); Warn("input",e);}
            if(!visible || settings || (command>0 && command!=3)) { payout.Cancel(); planUntil=0; }
            if(command>0) { visible=true; settings=false; boot=now+5; view=command; until=now+6; next=0; cachedUntil=0; }
            if(!visible || settings || (now<next && !payout.Pending)) return;
            next=now+.20;
            try
            {
                Markers.Positions.Clear();
                var d=Desk.Read();
                if(d==null)
                {
                    current=default; active=false; cachedUntil=0; planUntil=0; lastChecks=null;
                    if(command==3 || payout.Pending)
                    {
                        headline=payout.Pending ? T("已取消配钞，当前交易已切换", "Transaction changed. Payout canceled.") : T("请等剧情对话结束，出现付款单再按 F3", "Wait for the dialogue to end and the payment slip to appear, then press F3.");
                        idleUntil=now+4; boot=idleUntil;
                        payout.Cancel();
                        Desk.LogF3(null,headline);
                    }
                    else if(now>=idleUntil) headline=T("等待顾客递交单据", "Waiting for paperwork");
                    amount=plan=notes=checks=footer="";
                    return;
                }
                active=true; idleUntil=0;
                previous=current; current=d.Key;
                if(previous!=current)
                {
                    if(command==0) until=0;
                    cachedUntil=planUntil=0; lastChecks=null;
                }
                int mode=payout.Pending ? 3 : now<until ? view : 0;
                bool Want(int idx)=>mode==idx || mode==5 || (mode==0 && flags[idx-1]);
                headline=d.Head;
                footer="";
                amount=plan=notes=checks="";
                if(Want(3))
                {
                    try
                    {
                        if(command==3 || payout.Pending)
                        {
                            planUntil=0;
                            planResult=payout.Step(d,command==3,now,Payout.VisibleForm(d));
                            if(command==3 || !payout.Pending) Desk.LogF3(d,planResult);
                            if(!payout.Pending) until=now+4;
                            planUntil=now+4;
                        }
                        else if(command==5) planUntil=0;
                        plan=now<planUntil && (d.target==d.total || !planResult.StartsWith("+")) ? planResult : d.Suggest(false);
                    }
                    catch(Exception e){payout.Cancel(); Warn("drawer",e); plan=T("钱柜不可用，请手动配钞", "Drawer unavailable. Count out the cash by hand.");}
                }
                if(Want(2) || mode==3) amount=d.CashText;
                if(Want(4))
                {
                    try { notes=d.VerifyNotes(mode==4 || (mode==5 && !d.PaysCash)); }
                    catch(Exception e){Warn("bills",e); notes=T("未能验钞，请用紫外灯复核", "Check the notes under UV light.");}
                }
                if(Want(1) || (mode==3 && flags[0] && (d.pawn!=null || d.RequiresBook)))
                {
                    Markers.Documents(d);
                    try
                    {
                        long card=d.CardKey;
                        var book=d.BookKey;
                        if(now>=cachedUntil || d.total!=lastTotal || card!=lastCard || book!=lastBook)
                        {
                            lastCard=card;
                            lastBook=book;
                            lastTotal=d.total;
                            cachedUntil=now+1;
                            lastChecks=null;
                            lastChecks=d.Inspect();
                        }
                        checks=lastChecks ?? T("待核对", "Pending review");
                    }
                    catch(Exception e){Warn("inspection",e); checks=d.DocumentWarning ?? T("请手动核对单据", "Check documents by hand.");}
                }
                else if(mode==3 && flags[0]) checks=d.DocumentWarning ?? "";
                if(payout.Pending) footer=T("仅限本单  ·  最长等待 10 秒", "This transaction only  ·  Up to 10 seconds");
                else if(mode==5) footer=d.request!=null ? T("剧情付款  ·  F3 配钞", "Story payment  ·  F3 to count out cash") : T("综合审核  ·  盖章由你决定", "Full check  ·  You decide whether to stamp");
                else if(mode>0) footer=T("单项查看  ·  稍后恢复", "Single check  ·  Resuming shortly");
                else if(!flags.Take(4).Any(x=>x)) footer=T("按 F8 开启自动提示", "Press F8 to enable automatic hints.");
            }
            catch(Exception e)
            {
                payout.Cancel(); Warn("desk",e); next=now+1;
                current=default; active=false; headline=T("本次交易暂不可读", "Transaction unavailable"); amount=plan=notes=checks=footer="";
            }
        }
        public override void OnGUI()
        {
            if(!visible || (!active && !settings && Now>=boot)) return;
            try
            {
                var priorMode=HudLanguage.Mode;
                Panel.Draw(headline??T("柜员助手已就绪", "Teller Assistant is ready"),amount,plan,notes,checks,footer,settings,flags);
                if(settings && priorMode!=HudLanguage.Mode)
                {
                    RefreshLanguage();
                    try { if(languageFile!=null) File.WriteAllText(languageFile,Code); }
                    catch(Exception e) { Warn("save language",e); }
                }
                if(settings && optionState!=Options())
                {
                    optionState=Options();
                    if(file!=null) File.WriteAllText(file,optionState);
                }
            }
            catch(Exception e){Warn("overlay",e);}
        }
    }
}
