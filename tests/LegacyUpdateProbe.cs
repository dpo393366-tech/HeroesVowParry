using System;using System.IO;using System.Reflection;using System.Text.Json;using System.Security.Cryptography;using System.Linq;
class LegacyUpdateProbe {
 static void Check(bool b,string why){if(!b)throw new Exception(why);}
 static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
 static int Main(string[] a){try{
  var root=Path.GetFullPath(a[0]);var spec=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"probe.json"))).RootElement;
  var asm=Assembly.LoadFrom(spec.GetProperty("updater").GetString());var type=asm.GetType(spec.GetProperty("engine").GetString(),true);
  var flags=BindingFlags.Static|BindingFlags.NonPublic;var read=type.GetMethod("ReadRelease",flags);var apply=type.GetMethod("Apply",flags);
  var chosen=((string url,string hash))read.Invoke(null,new object[]{File.ReadAllBytes(a[1])});
  var file=Path.GetFileName(new Uri(chosen.url).AbsolutePath);Check(file==spec.GetProperty("channel").GetString(),"Wrong channel "+file);
  var zip=File.ReadAllBytes(Path.Combine(a[2],file));Check(Hash(zip).Equals(chosen.hash,StringComparison.OrdinalIgnoreCase),"Digest mismatch");
  var owned=type.GetMethod("OwnedInstallation",flags);if(owned!=null)Check((bool)owned.Invoke(null,new object[]{root}),"Original standalone not owned");
  var paths=spec.GetProperty("destinations").EnumerateArray().Select(x=>x.GetString()).ToArray();var before=paths.Select(File.ReadAllBytes).ToArray();
  var preserve=spec.GetProperty("preserved").EnumerateArray().Select(x=>x.GetString()).ToArray();var kept=preserve.Select(File.ReadAllBytes).ToArray();
  bool rejected=false;try{apply.Invoke(null,new object[]{root,zip,new string('0',64),(Action<string>)Console.WriteLine,null});}catch(TargetInvocationException){rejected=true;}
  Check(rejected,"Bad hash accepted");for(int i=0;i<paths.Length;i++)Check(File.ReadAllBytes(paths[i]).SequenceEqual(before[i]),"Corrupt update wrote a file");
  apply.Invoke(null,new object[]{root,zip,chosen.hash,(Action<string>)Console.WriteLine,null});
  var expected=spec.GetProperty("expected").EnumerateArray().Select(x=>x.GetString()).ToArray();
  for(int i=0;i<paths.Length;i++)Check(Hash(File.ReadAllBytes(paths[i]))==expected[i],"Updated DLL differs "+paths[i]);
  apply.Invoke(null,new object[]{root,zip,chosen.hash,(Action<string>)Console.WriteLine,(Action<int>)(i=>throw new Exception("Unchanged repeat wrote a DLL"))});
  for(int i=0;i<preserve.Length;i++)Check(File.ReadAllBytes(preserve[i]).SequenceEqual(kept[i]),"Settings/save/unrelated file changed");
  Console.WriteLine("PASS original updater binary: channel discovery, checksum rejection, actual DLL replacement, repeat no-op, settings/save preservation. "+spec.GetProperty("caseName").GetString());return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}}
}
