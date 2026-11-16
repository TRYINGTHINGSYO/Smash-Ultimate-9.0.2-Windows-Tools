// SPDX-License-Identifier: GPL-3.0-only
// Modified 2026-11-16: add read-only preflight and validate command-line options.
// Reviewed replacement for launcher_9_0_2.c; only configures and starts the local runtime.
using System;
using System.IO;
using System.Diagnostics;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Collections;
class NetworkLauncher {
 static bool ValidAddress(string address) {
  IPAddress ip; string[] octets=address.Split('.'); byte first;
  return octets.Length==4 && IPAddress.TryParse(address,out ip) && ip.AddressFamily==System.Net.Sockets.AddressFamily.InterNetwork && byte.TryParse(octets[0],out first) && first>0 && first<224;
 }
 static int Preflight(string root) {
  foreach(string file in new[]{"runtime\\ssbu_user.exe","runtime\\ssbu_game_eh_o1.dll","binaries\\9.0.2\\main.elf"})
   if(!File.Exists(Path.Combine(root,file))) return 2;
  return Directory.Exists(Path.Combine(root,"romfs"))?0:2;
 }
 [STAThread] static int Main(string[] args) {
  string root=AppDomain.CurrentDomain.BaseDirectory;
  if(args.Length==1 && args[0]=="--check") return Preflight(root);
  bool check=args.Length==2 && args[0]=="--network-check";
  if(args.Length>0 && !check) return 2;
  string role;
#if HOST
  role="host";
#elif JOIN
  role="join";
#else
  role="offline";
#endif
  if(check) { if(args[1]!="host" && args[1]!="join") return 2; role=args[1]; }
  try {
   string exe=Path.Combine(root,"runtime","ssbu_user.exe"), elf=Path.Combine(root,"binaries","9.0.2","main.elf");
   if(Preflight(root)!=0) throw new Exception("Place the tools beside your own compatible runtime, binaries and romfs folders. The custom game DLL is also required.");
   if(!check && Process.GetProcessesByName("ssbu_user").Length>0) throw new Exception("Close the running Smash game first, then start Host or Join again.");
   string address="";
   if(role=="join") {
    if(check) address="127.0.0.1";
    else {
     string ini=File.ReadAllText(Path.Combine(root,"config","radmin.ini"));
     Match m=Regex.Match(ini,@"(?m)^\s*host_ip\s*=\s*([^;\r\n]*)"); address=m.Success?m.Groups[1].Value.Trim():"";
     if(!ValidAddress(address))
      throw new Exception("Set host_ip in config\\radmin.ini to the host's Radmin IPv4 address, then run Join again.");
    }
   }
   Directory.CreateDirectory(Path.Combine(root,"logs"));
   string save=Path.Combine(root,check?"network-check-saves-"+role:"saves"); Directory.CreateDirectory(save);
   ProcessStartInfo start=new ProcessStartInfo(exe,"\""+elf+"\" 0") { WorkingDirectory=Path.Combine(root,"runtime"),UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true };
   foreach(DictionaryEntry entry in Environment.GetEnvironmentVariables()) { string key=(string)entry.Key; if(key.StartsWith("SSBU_",StringComparison.OrdinalIgnoreCase)) start.EnvironmentVariables.Remove(key); }
   var env=start.EnvironmentVariables;
   env["SSBU_EXPERIMENTAL_9_0_2"]="1"; env["SSBU_ROMFS"]=Path.Combine(root,"romfs"); env["SSBU_USERDATA"]=save;
   env["SSBU_CONFIG"]=Path.Combine(root,"config","controllers.ini"); env["SSBU_GRAPHICS_CONFIG"]=Path.Combine(root,"config","graphics.ini");
   env["SSBU_ONLINE"]=role=="offline"?"0":role=="host"?"host:39500":"join:"+address+":39500";
   env["SSBU_ONLINE_CODE"]="ssbu-902-radmin1"; env["SSBU_ONLINE_LOG"]="1"; env["SSBU_ONLINE_PORT"]="0";
   env["SSBU_ONLINE_DIRECT"]="0"; env["SSBU_ONLINE_UPNP"]="off"; env["SSBU_ONLINE_STUN"]="off";
   env["SSBU_RB_NET"]="0"; env["SSBU_RUNAHEAD"]="0"; env["SSBU_VK_PREP"]="0"; env["SSBU_MENU"]="1"; env["SSBU_PAD_BACKEND"]="sdl"; env["SSBU_SKIP_MOVIES"]="1";
   if(check) { env["SSBU_NETWORK_SELFTEST"]=role; env["SSBU_SHOW"]="0"; env["SSBU_AUDIO_MUTE"]="1"; }
   string log=Path.Combine(root,"logs",check?"replacement-check-"+role+".log":"launch-"+role+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff")+".log");
   object sync=new object();
   using(StreamWriter output=new StreamWriter(log)) {
    output.AutoFlush=true; output.WriteLine("Reviewed multiplayer launcher; mode="+role+"; SSBU_ONLINE="+env["SSBU_ONLINE"]);
    using(Process child=new Process()) {
     child.StartInfo=start;
     DataReceivedEventHandler receive=(s,e)=>{ if(e.Data!=null) lock(sync) output.WriteLine(e.Data); };
     child.OutputDataReceived+=receive; child.ErrorDataReceived+=receive;
     child.Start(); child.BeginOutputReadLine(); child.BeginErrorReadLine(); child.WaitForExit();
     return child.ExitCode;
    }
   }
  } catch(Exception ex) { if(!check) MessageBox.Show(ex.Message,"Smash experimental launcher",MessageBoxButtons.OK,MessageBoxIcon.Warning); return 1; }
 }
}
