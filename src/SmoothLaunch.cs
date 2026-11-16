// SPDX-License-Identifier: GPL-3.0-only
// Modified 2026-11-16: check launcher before display changes; recover abandoned mutex ownership.
using System;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
class SmoothLaunch {
 [StructLayout(LayoutKind.Explicit, CharSet=CharSet.Unicode,Size=220)] struct Mode {
  [FieldOffset(68)] public short size;
  [FieldOffset(72)] public int fields;
  [FieldOffset(168)] public int bits;
  [FieldOffset(172)] public int width;
  [FieldOffset(176)] public int height;
  [FieldOffset(184)] public int hz;
 }
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool EnumDisplaySettings(string device,int n,ref Mode mode);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int ChangeDisplaySettings(ref Mode mode,int flags);
 static bool ShouldAdjustRefresh(int hz) { return hz>60 && Math.Abs(hz/60.0-Math.Round(hz/60.0))>0.025; }
 [STAThread] static int Main(string[] args) {
  string root=AppDomain.CurrentDomain.BaseDirectory;
  if(args.Length==1 && args[0]=="--check") return File.Exists(Path.Combine(root,"Play Smash Ultimate 9.0.2.exe"))?0:2;
  string file=args.Length>0?args[0]:"Play Smash Ultimate 9.0.2.exe";
  if(file!="Play Smash Ultimate 9.0.2.exe" && file!="Host Radmin Match.exe" && file!="Join Radmin Match.exe") return 2;
  if(!File.Exists(Path.Combine(root,file))) return 2;
  using(Mutex mutex=new Mutex(false,"Local\\SmashUltimateSmoothLauncher")) {
   try { if(!mutex.WaitOne(0)) return 0; } catch(AbandonedMutexException) { /* Ownership was granted; the previous holder exited. */ }
   Mode original=new Mode(); original.size=220; bool changed=false;
   try {
    if(Process.GetProcessesByName("ssbu_user").Length>0) { MessageBox.Show("Smash is already running.","Smash Ultimate"); return 0; }
    if(EnumDisplaySettings(null,-1,ref original) && ShouldAdjustRefresh(original.hz)) {
     Mode best=new Mode(); int bestHz=0;
     for(int i=0;;i++) {
      Mode m=new Mode(); m.size=220; if(!EnumDisplaySettings(null,i,ref m)) break;
      if(m.width==original.width && m.height==original.height && m.bits==original.bits && (m.hz==120 || m.hz==60) && m.hz<original.hz && m.hz>bestHz) { best=m; bestHz=m.hz; }
     }
     if(bestHz>0) { best.fields=0x400000; changed=ChangeDisplaySettings(ref best,4)==0; if(changed) Thread.Sleep(500); }
    }
    using(Process launcher=Process.Start(new ProcessStartInfo(Path.Combine(root,file)) { WorkingDirectory=root,UseShellExecute=false,CreateNoWindow=true })) {
     launcher.WaitForExit(10000);
     Process runtime=null;
     for(int i=0;i<100 && runtime==null;i++) {
      foreach(Process p in Process.GetProcessesByName("ssbu_user")) {
       try { if(string.Equals(p.MainModule.FileName,Path.Combine(root,"runtime","ssbu_user.exe"),StringComparison.OrdinalIgnoreCase)) { runtime=p; break; } } catch {} p.Dispose();
      }
      if(runtime==null) Thread.Sleep(100);
     }
     if(runtime!=null) using(runtime) { runtime.WaitForExit(); }
     else if(launcher.HasExited && launcher.ExitCode!=0) return launcher.ExitCode;
    }
    return 0;
   } catch(Exception ex) { MessageBox.Show(ex.Message,"Smash Ultimate launch",MessageBoxButtons.OK,MessageBoxIcon.Error); return 1; }
   finally { if(changed) { original.fields=0x400000; ChangeDisplaySettings(ref original,0); } mutex.ReleaseMutex(); }
  }
 }
}
