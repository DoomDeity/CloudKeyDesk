using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using Microsoft.Win32;

// No network, browser/session stores, arbitrary key files or recursive scans.
internal sealed class Sources {
    internal sealed class Item {internal Site Site; internal string Source; internal string[] Values;}
    internal List<Item> Items=new List<Item>();
    internal int Skipped;
    internal void Add(string id,string label,params string[] values){
        var s=Site.Resolve(id);
        if(s==null||s.Alias||s.Id=="token"||s.Vars.Length!=values.Length||values.All(string.IsNullOrWhiteSpace))return;
        Items.Add(new Item{Site=s,Source=label,Values=values});
    }
    void ReadSafely(Action read){try{read();}catch(Exception){Skipped++;}}
    static string Plain(string path){
        var f=new FileInfo(path);
        if(!f.Exists||f.Length>2097152||(f.Attributes&FileAttributes.ReparsePoint)!=0)return null;
        return File.ReadAllText(path).Trim();
    }
    static object Json(string path){
        var txt=Plain(path);
        if(string.IsNullOrEmpty(txt))return null;
        return new JavaScriptSerializer{RecursionLimit=48,MaxJsonLength=2097152}.DeserializeObject(txt);
    }
    static string Get(object o,string key){
        foreach(var name in key.Split('.')){
            var obj=o as Dictionary<string,object>;
            if(obj==null||!obj.TryGetValue(name,out o))return null;
        }
        return o as string;
    }
    void FromFile(string root,string file,string id,params string[] fields){
        ReadSafely(delegate{
            var obj=Json(Path.Combine(root,file));
            Add(id,file,fields.Select(k=>Get(obj,k)).ToArray());
        });
    }
    // Keep legacy names for these local tools; never assume an endpoint from the spelling.
    static readonly string[] ExtraNames={"QWEN_API_KEY","DOUBAO_API_KEY","KIMI_API_KEY","XIAOMI_API_KEY","ZHIPU_API_KEY","HUNYUAN_API_KEY"};
    internal void Variables(string source,Func<string,string> read){
        foreach(var site in Site.List.Where(t=>!t.Alias&&t.Id!="token")){
            if(site.Id=="aliyun"&&!String.IsNullOrWhiteSpace(read("ALIBABA_CLOUD_SECURITY_TOKEN")))continue;
            if(site.Id=="tencentcloud"&&!String.IsNullOrWhiteSpace(read("TENCENTCLOUD_SESSION_TOKEN")))continue;
            if(site.Id=="xfvoice"&&String.IsNullOrWhiteSpace(read("XFYUN_APP_ID"))&&!String.IsNullOrWhiteSpace(read("XFYUN_APPID")))continue;
            Add(site.Id,source,site.Vars.Select(k=>read(k)).ToArray());
        }
        if(!String.IsNullOrWhiteSpace(read("XFYUN_APPID")))
            Add("xfvoice",source+" · APPID 别名",read("XFYUN_APPID"),read("XFYUN_API_KEY"),read("XFYUN_API_SECRET"));
        foreach(string name in ExtraNames){
            string value=read(name);
            if(String.IsNullOrWhiteSpace(value))continue;
            var custom=Site.Resolve("token").Named(name.Split('_')[0]);
            custom.Variable=name;custom.DisplayName=custom.Profile;custom.Title=custom.Profile+" · 本机原名";
            Items.Add(new Item{Site=custom,Source=source,Values=new[]{value}});
        }
    }
    void DotEnv(string root,string file){
        ReadSafely(delegate{
            string text=Plain(Path.Combine(root,file));if(text==null)return;
            var map=new Dictionary<string,string>();
            foreach(string line in text.Split('\n')){
                string t=line.Trim();if(t.StartsWith("export "))t=t.Substring(7);
                int eq=t.IndexOf('=');if(eq<1||t.StartsWith("#"))continue;
                string k=t.Substring(0,eq).Trim(),v=t.Substring(eq+1).Trim();
                if(k=="ALIBABA_CLOUD_SECURITY_TOKEN"||k=="TENCENTCLOUD_SESSION_TOKEN"){map[k]="present";continue;}
                if(!Vault.Names.Contains(k)&&!ExtraNames.Contains(k)&&k!="VOLCENGINE_ARK_API_KEY"&&k!="XFYUN_APPID")continue;
                if(v.Length>=2&&(v[0]=='"'||v[0]=='\'')&&v[0]==v[v.Length-1])v=v.Substring(1,v.Length-2);
                if(!v.StartsWith("$")&&!v.StartsWith("%"))map[k]=v;
            }
            Variables(file,k=>map.ContainsKey(k)?map[k]:null);
            if(map.ContainsKey("VOLCENGINE_ARK_API_KEY"))Add("ark",file+" · 方舟",map["VOLCENGINE_ARK_API_KEY"]);
        });
    }
    internal void Files(string home){
        foreach(string file in new[]{".codex/secrets/model-router.env",".workbuddy/.env",".arkcli/.env",".codex/.env",".hermes/.env"})DotEnv(home,file);
        FromFile(home,".codex/credentials/ticnote-api.json","ticnote","appkey");
        FromFile(home,".meitu/credentials.json","meitu","api_key","api_secret");
        FromFile(home,".lingzao/config.json","lingzao","api_key");
        FromFile(home,".fal/config.json","fal","key");
        FromFile(home,".bailian/config.json","bailian","api_key");
        FromFile(home,".rnote/config.json","rnote","api_key");
        FromFile(home,".scrapegraphai/config.json","sgai","api-key");
        ReadSafely(delegate{
            var obj=Json(Path.Combine(home,".openclaw/openclaw.json"));
            if(obj!=null)Variables("OpenClaw · env",k=>Get(obj,"env."+k));
        });
        ReadSafely(delegate{
            Add("ima","ima 用户配置",Plain(Path.Combine(home,".config/ima/api_key")),Plain(Path.Combine(home,".config/ima/client_id")));
        });
        ReadSafely(delegate{
            var roots=Json(Path.Combine(home,".config/siyuan/workspace.json")) as object[];
            if(roots==null)return;
            int index=0;
            foreach(var dir in roots.OfType<string>().Take(24)){
                if(!System.Text.RegularExpressions.Regex.IsMatch(dir,@"^[a-zA-Z]:[\\/]")||new DriveInfo(dir.Substring(0,1)).DriveType!=DriveType.Fixed)continue;
                var o=Json(Path.Combine(dir,"conf","conf.json"));
                Add("siyuan","思源工作空间 "+(++index),Get(o,"api.token"));
            }
        });
    }
    internal static Sources Scan(){
        var src=new Sources();
#if !OFFLINE_TEST
        src.ReadSafely(delegate{src.Variables("Windows 用户变量",k=>Environment.GetEnvironmentVariable(k,EnvironmentVariableTarget.User));});
        src.ReadSafely(delegate{src.Variables("Windows 系统变量",k=>Environment.GetEnvironmentVariable(k,EnvironmentVariableTarget.Machine));});
        src.Files(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
#endif
        return src;
    }
}