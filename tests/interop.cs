using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;
class Interop{
 static int Main(string[] args){
  var key=Encoding.UTF8.GetBytes("Sample-中文-2026-"+(char)0x96ea);
  var all=new Dictionary<string,string>();
  foreach(var s in Site.List.Where(t=>!t.Alias&&t.Id!="token"))foreach(var k in s.Vars)all[k]=k=="QWEATHER_API_HOST"?"test.abc.qweatherapi.com":"TestKey_"+k;
  all["CLOUDKEY_TOKEN@办公"]="Demo_0123456789";
  all["#CLOUDKEY_TOKEN@办公"]="示例｜标签".Replace('｜','·')+"|EXAMPLE_API_KEY";
  all["DEEPSEEK_API_KEY@备用"]=new string('X',250);
  all["IMA_OPENAPI_APIKEY@2"]="sample_additional_ima";
  all["IMA_OPENAPI_CLIENTID@2"]=all["IMA_OPENAPI_CLIENTID"];
  Vault.Check(all);
  if(args.Length==0){File.WriteAllBytes("win.ckbackup",Portable.Seal(all,key));Console.WriteLine("Windows wrote "+Portable.Groups(all).Length);return 0;}
  var decoded=Portable.Load("mac.ckbackup",key);
  if(decoded.Count!=all.Count||!all.All(k=>decoded[k.Key]==k.Value))return 1;
  Console.WriteLine("Windows verified "+Portable.Groups(decoded).Length+" groups; "+decoded.Count+" fields");return 0;
 }
}
