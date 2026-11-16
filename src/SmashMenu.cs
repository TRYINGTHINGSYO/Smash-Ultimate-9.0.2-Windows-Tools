// SPDX-License-Identifier: GPL-3.0-only
// Modified 2026-11-16: tolerate missing configuration and strengthen read-only checks.
using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Net;
using System.Collections.Generic;

class SmashMenu : Form {
    static readonly string Root = AppDomain.CurrentDomain.BaseDirectory;
    readonly Color Ink = Color.FromArgb(239,242,248), Muted = Color.FromArgb(166,175,192);
    readonly Dictionary<string,ComboBox> fields = new Dictionary<string,ComboBox>();
    bool smooth=false; Panel content; Label status; TextBox host; NumericUpDown volume;
    string Graphics { get { return Path.Combine(Root,"config","graphics.ini"); } }
    [STAThread] static void Main(string[] args) {
        if (args.Length > 0 && args[0] == "--check") {
            foreach(string f in new[]{"Play Smash Ultimate 9.0.2.exe","Host Radmin Match.exe","Join Radmin Match.exe","Smooth Launch.exe","config\\graphics.ini","runtime\\ssbu_user.exe","runtime\\ssbu_game_eh_o1.dll","binaries\\9.0.2\\main.elf"})
                if(!File.Exists(Path.Combine(Root,f))) Environment.Exit(2);
            if(!Directory.Exists(Path.Combine(Root,"romfs"))) Environment.Exit(2);
            return;
        }
        Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new SmashMenu());
    }
    SmashMenu() {
        Text="Super Smash Bros. Ultimate - Launcher"; ClientSize=new Size(940,620); MinimumSize=new Size(956,659);
        StartPosition=FormStartPosition.CenterScreen; BackColor=Color.FromArgb(18,22,31); ForeColor=Ink;
        Font=new Font("Segoe UI",10); AutoScaleMode=AutoScaleMode.Dpi;
        try { Icon=Icon.ExtractAssociatedIcon(Path.Combine(Root,"Play Smash Ultimate 9.0.2.exe")); } catch {}
        Panel nav=new Panel { Dock=DockStyle.Left,Width=220,BackColor=Color.FromArgb(26,31,43) }; Controls.Add(nav);
        Label brand=LabelAt(nav,"SUPER SMASH\nBROS. ULTIMATE",20,30,185,75,18); brand.Font=new Font("Segoe UI",14,FontStyle.Bold);
        LabelAt(nav,"PC / EXPERIMENTAL 9.0.2",20,112,190,25,9).ForeColor=Muted;
        string[] names={"Play","Settings","Multiplayer","Help"};
        for(int i=0;i<names.Length;i++) { string name=names[i]; Button b=ButtonAt(nav,name,16,170+i*55,188,45); b.Click+=(s,e)=>ShowPage(name); }
        Button folder=ButtonAt(nav,"Open game folder",16,550,188,36); folder.Anchor=AnchorStyles.Left|AnchorStyles.Bottom; folder.Click+=(s,e)=>Open(Root);
        content=new Panel { Left=245,Top=24,Width=660,Height=535,Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right }; Controls.Add(content);
        status=LabelAt(this,"Ready",245,578,660,26,9); status.Anchor=AnchorStyles.Bottom|AnchorStyles.Left; status.ForeColor=Muted;
        ShowPage("Play");
    }
    Label LabelAt(Control p,string t,int x,int y,int w,int h,float size) { Label l=new Label { Text=t,Left=x,Top=y,Width=w,Height=h,Font=new Font("Segoe UI",size),ForeColor=Ink }; p.Controls.Add(l); return l; }
    Button ButtonAt(Control p,string t,int x,int y,int w,int h) { Button b=new Button { Text=t,Left=x,Top=y,Width=w,Height=h,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(43,51,69),ForeColor=Ink,Cursor=Cursors.Hand }; b.FlatAppearance.BorderSize=0; p.Controls.Add(b); return b; }
    void Open(string path) { try { Process.Start(new ProcessStartInfo(path) { UseShellExecute=true }); } catch(Exception ex) { Error(ex.Message); } }
    void Error(string text) { MessageBox.Show(this,text,"Smash Ultimate",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
    void ShowPage(string page) {
        content.Controls.Clear(); fields.Clear(); LabelAt(content,page.ToUpperInvariant(),0,0,640,55,28);
        if(page=="Play") {
            LabelAt(content,"READY TO SMASH",0,100,630,60,32).Font=new Font("Segoe UI",32,FontStyle.Bold);
            LabelAt(content,"Your local PC build, with your existing saves and controls.",0,175,640,40,12).ForeColor=Muted;
            Button play=ButtonAt(content,"PLAY GAME",0,245,380,70); play.BackColor=Color.FromArgb(193,49,55); play.Font=new Font("Segoe UI",17,FontStyle.Bold); play.Click+=(s,e)=>Launch("Play Smash Ultimate 9.0.2.exe");
            CheckBox smoothBox=new CheckBox { Left=0,Top=330,Width=640,Height=30,Text="Frame-pacing helper (temporary supported 120/60 Hz; restores on normal exit)",Checked=smooth,ForeColor=Ink }; smoothBox.CheckedChanged+=(s,e)=>smooth=smoothBox.Checked; content.Controls.Add(smoothBox);
            LabelAt(content,"F1 / Home: in-game settings and controller mapping\nF11: fullscreen   |   F2: performance overlay",0,380,640,65,11).ForeColor=Muted;
            LabelAt(content,"Experimental 9.0.2 / multiplayer helpers; full matches unverified",0,465,640,30,10).ForeColor=Muted;
        } else if(page=="Settings") {
            LabelAt(content,"Applied when you next start the game.",0,60,640,30,10).ForeColor=Muted;
            Field("Display mode","window",new[]{"windowed","borderless","fullscreen"},105);
            Field("Render resolution","resolution_scale",new[]{"0.50","0.75","1.0","1.25","1.50","2.0"},160);
            Field("Vertical sync","vsync",new[]{"auto","display","clock","off","on","mailbox"},215);
            Field("Performance stats","stats_overlay",new[]{"off","on"},270);
            LabelAt(content,"Volume",0,335,220,30,11);
            volume=new NumericUpDown { Left=240,Top=330,Width=140,Minimum=0,Maximum=100,Value=100 }; decimal v; if(decimal.TryParse(Read("volume"),out v)) volume.Value=Math.Min(100,Math.Max(0,v)); content.Controls.Add(volume);
            Button save=ButtonAt(content,"Save settings",0,410,200,48); save.BackColor=Color.FromArgb(193,49,55); save.Click+=(s,e)=>SaveSettings();
            Button controls=ButtonAt(content,"Controller settings",220,410,210,48); controls.Click+=(s,e)=>MessageBox.Show(this,"Start the game, then press F1 or Home and select Controls to remap your keyboard or controller.","Controller settings");
        } else if(page=="Multiplayer") {
            LabelAt(content,"RADMIN / LOCAL WIRELESS",0,70,640,35,17);
            LabelAt(content,"Both PCs need a reachable private network and matching custom builds.\nLocal Wireless support depends on the runtime; full matches are unverified.",0,120,640,65,11).ForeColor=Muted;
            Button h=ButtonAt(content,"Host a match",0,205,230,55); h.Click+=(s,e)=>Launch("Host Radmin Match.exe");
            LabelAt(content,"Host IPv4 address",0,295,200,30,11);
            host=new TextBox { Left=215,Top=290,Width=240,Text=ReadHost() }; content.Controls.Add(host);
            Button j=ButtonAt(content,"Save address & join",0,345,300,55); j.Click+=(s,e)=>Join();
            LabelAt(content,"Experimental networking: a complete match between separate PCs\nhas not been verified in the supplied build notes.",0,435,640,55,10).ForeColor=Muted;
        } else {
            LabelAt(content,"QUICK CONTROLS",0,80,640,35,18);
            LabelAt(content,"F1 / Home     Settings and controller mapping\nF11                 Toggle fullscreen\nF2                   Performance stats\nXbox A           Confirm / attack\nXbox B           Back / special",0,135,640,180,12);
            Button saves=ButtonAt(content,"Open saves",0,350,190,45); saves.Click+=(s,e)=>Open(Path.Combine(Root,"saves"));
            Button logs=ButtonAt(content,"Open logs",210,350,190,45); logs.Click+=(s,e)=>Open(Path.Combine(Root,"logs"));
            Button notes=ButtonAt(content,"Build & networking notes",0,415,400,45); notes.Click+=(s,e)=>Open(Path.Combine(Root,"RADMIN-START-HERE.txt"));
        }
    }
    static string ReadValue(string text,string key,string fallback) {
        Match m=Regex.Match(text,@"(?m)^[ \t]*"+Regex.Escape(key)+@"[ \t]*=[ \t]*([^\r\n;]*)");
        return m.Success?m.Groups[1].Value.Trim():fallback;
    }
    string Read(string key) {
        string fallback=key=="window"?"windowed":key=="resolution_scale"?"1.0":key=="vsync"?"auto":key=="stats_overlay"?"off":key=="volume"?"100":"";
        return File.Exists(Graphics)?ReadValue(File.ReadAllText(Graphics),key,fallback):fallback;
    }
    void Field(string label,string key,string[] values,int y) {
        LabelAt(content,label,0,y+4,220,32,11); ComboBox b=new ComboBox { Left=240,Top=y,Width=290,DropDownStyle=ComboBoxStyle.DropDownList }; b.Items.AddRange(values);
        string current=Read(key); if(!b.Items.Contains(current)) b.Items.Add(current); b.SelectedItem=current; content.Controls.Add(b); fields[key]=b;
    }
    static string Set(string text,string key,string value) {
        string pattern=@"(?m)^([ \t]*"+Regex.Escape(key)+@"[ \t]*=[ \t]*)[^\r\n]*";
        return Regex.IsMatch(text,pattern)?Regex.Replace(text,pattern,m=>m.Groups[1].Value+value):text+Environment.NewLine+key+" = "+value+Environment.NewLine;
    }
    bool Running() { return Process.GetProcessesByName("ssbu_user").Length>0; }
    void SaveSettings() {
        if(Running()) { Error("Close Smash before saving graphics settings."); return; }
        try { string text=File.Exists(Graphics)?File.ReadAllText(Graphics):""; foreach(var f in fields) text=Set(text,f.Key,Convert.ToString(f.Value.SelectedItem)); text=Set(text,"volume",volume.Value.ToString()); text=Set(text,"profile","custom");
            Directory.CreateDirectory(Path.GetDirectoryName(Graphics)); if(File.Exists(Graphics)) File.Copy(Graphics,Graphics+".before-menu-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff"),false); File.WriteAllText(Graphics,text); status.Text="Settings saved. Ready for your next game.";
        } catch(Exception ex) { Error(ex.Message); }
    }
    string ReadHost() { string file=Path.Combine(Root,"config","radmin.ini"); return File.Exists(file)?ReadValue(File.ReadAllText(file),"host_ip",""):""; }
    void Join() {
        IPAddress ip; string address=host.Text.Trim(); string[] octets=address.Split('.'); byte first;
        if(octets.Length!=4 || !IPAddress.TryParse(address,out ip) || ip.AddressFamily!=System.Net.Sockets.AddressFamily.InterNetwork || !byte.TryParse(octets[0],out first) || first==0 || first>=224) { Error("Enter your host PC's reachable IPv4 address."); return; }
        try { string path=Path.Combine(Root,"config","radmin.ini"); Directory.CreateDirectory(Path.GetDirectoryName(path)); string text="[Radmin]"+Environment.NewLine; if(File.Exists(path)) { text=File.ReadAllText(path); File.Copy(path,path+".before-menu-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff")); } File.WriteAllText(path,Set(text,"host_ip",address)); Launch("Join Radmin Match.exe"); } catch(Exception ex) { Error(ex.Message); }
    }
    void Launch(string file) {
        if(Running()) { Error("Smash is already running."); return; }
        try { string target=smooth ? "Smooth Launch.exe" : file; ProcessStartInfo start=new ProcessStartInfo(Path.Combine(Root,target)) { WorkingDirectory=Root,UseShellExecute=true }; if(smooth) start.Arguments="\""+file+"\""; Process.Start(start); status.Text="Started Smash Ultimate. The game may take a moment to load."; } catch(Exception ex) { Error(ex.Message); }
    }
}
