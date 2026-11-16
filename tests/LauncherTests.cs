// SPDX-License-Identifier: GPL-3.0-only
// Game-independent regression tests. Never starts the game or calls display APIs.
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

class LauncherTests {
 static int passed;
 static void Check(bool ok,string label) {
  if(!ok) throw new Exception(label);
  passed++; Console.WriteLine("PASS: "+label);
 }
 static object Call(Type type,string name,params object[] args) {
  return type.GetMethod(name,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args);
 }
 static int Run(string file,string args) {
  using(Process p=Process.Start(new ProcessStartInfo(file,args) { UseShellExecute=false,CreateNoWindow=true })) {
   if(!p.WaitForExit(10000)) { p.Kill(); throw new Exception("Tool preflight timed out"); }
   return p.ExitCode;
  }
 }
 static int Main() {
  string root=AppDomain.CurrentDomain.BaseDirectory;
  string fixtureRoot=Path.GetFullPath(Path.Combine(root,"test-fixtures"))+Path.DirectorySeparatorChar;
  string fixture=Path.GetFullPath(Path.Combine(fixtureRoot,Guid.NewGuid().ToString("N")));
  try {
   Type menu=Assembly.LoadFrom(Path.Combine(root,"Smash Ultimate Menu.exe")).GetType("SmashMenu");
   string ini="; comment\r\nhost_ip = ; blank on purpose\r\nkeep=yes\r\n";
   string updated=(string)Call(menu,"Set",ini,"host_ip","192.0.2.10");
   Check(updated.Contains("host_ip = 192.0.2.10\r\nkeep=yes"),"Updating an empty INI value preserves the following line");
   Check((string)Call(menu,"ReadValue",ini,"host_ip","fallback")=="","An empty INI value does not consume the following line");
   Check((string)Call(menu,"ReadValue"," host_ip = 192.0.2.10 ; note\n","host_ip","")=="192.0.2.10","INI spaces and inline comments are accepted");
   Check((string)Call(menu,"ReadValue",ini,"missing","default")=="default","Missing INI keys have defaults");
   Check(((string)Call(menu,"Set","keep=yes\n","new_key","value")).Contains("new_key = value"),"New settings can be appended");

   Type network=Assembly.LoadFrom(Path.Combine(root,"Play Smash Ultimate 9.0.2.exe")).GetType("NetworkLauncher");
   foreach(string address in new[]{"192.0.2.10","127.0.0.1"})
    Check((bool)Call(network,"ValidAddress",address),"Accept IPv4 "+address);
   foreach(string address in new[]{"", "127.1", "::1", "0.1.2.3", "224.1.2.3", "999.1.2.3", "example.invalid"})
    Check(!(bool)Call(network,"ValidAddress",address),"Reject unsupported host address "+address);

   Directory.CreateDirectory(fixture);
   Check((int)Call(network,"Preflight",fixture)==2,"Preflight rejects missing game components");
   Directory.CreateDirectory(Path.Combine(fixture,"runtime"));
   Directory.CreateDirectory(Path.Combine(fixture,"binaries","9.0.2"));
   Directory.CreateDirectory(Path.Combine(fixture,"romfs"));
   // These are empty existence-check fixtures, not executable game files.
   foreach(string file in new[]{"runtime/ssbu_user.exe","runtime/ssbu_game_eh_o1.dll","binaries/9.0.2/main.elf"})
    File.WriteAllText(Path.Combine(fixture,file),"");
   Check((int)Call(network,"Preflight",fixture)==0,"Preflight accepts a complete path layout without executing it");
   File.Delete(Path.Combine(fixture,"runtime","ssbu_game_eh_o1.dll"));
   Check((int)Call(network,"Preflight",fixture)==2,"Preflight requires the separate game DLL");

   Type smooth=Assembly.LoadFrom(Path.Combine(root,"Smooth Launch.exe")).GetType("SmoothLaunch");
   foreach(int hz in new[]{60,120,240}) Check(!(bool)Call(smooth,"ShouldAdjustRefresh",hz),"Leave a 60 Hz multiple unchanged: "+hz);
   foreach(int hz in new[]{144,165}) Check((bool)Call(smooth,"ShouldAdjustRefresh",hz),"Recognize a non-60 Hz multiple: "+hz);
   Type mode=smooth.GetNestedType("Mode",BindingFlags.NonPublic);
   Check(Marshal.SizeOf(mode)==220 && Marshal.OffsetOf(mode,"hz").ToInt32()==184,"Display-mode interop layout matches DEVMODEW");

   foreach(string name in new[]{"Play Smash Ultimate 9.0.2.exe","Host Radmin Match.exe","Join Radmin Match.exe"}) {
    Check(Run(Path.Combine(root,name),"--check")==2,name+": missing-runtime preflight exits without UI");
    Check(Run(Path.Combine(root,name),"--unsupported-option")==2,name+": reject unsupported arguments without launch");
   }
   Check(Run(Path.Combine(root,"Smash Ultimate Menu.exe"),"--check")==2,"Menu preflight reports missing runtime");
   Check(Run(Path.Combine(root,"Smooth Launch.exe"),"--check")==0,"Refresh helper checks launcher presence without changing refresh rate");
   Check(Run(Path.Combine(root,"Smooth Launch.exe"),"unapproved.exe")==2,"Refresh helper rejects non-allowlisted programs before display access");
   Console.WriteLine(passed+" game-independent checks passed.");
   return 0;
  } catch(Exception ex) { Console.Error.WriteLine(ex); return 1; }
  finally {
   if(fixture.StartsWith(fixtureRoot,StringComparison.OrdinalIgnoreCase) && Directory.Exists(fixture)) Directory.Delete(fixture,true);
  }
 }
}
