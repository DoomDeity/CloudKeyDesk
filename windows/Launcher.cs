using System;
using System.Linq;
class Launcher {
    public static int Main(string[] args){
        if(args.Length==0||args[0]=="--help"){
            Console.WriteLine("本机 API 密钥助手 2.6.2  |  只运行可信程序。请勿在命令行输入密钥。");
            Console.WriteLine("ckrun --list     查看代号和地址     ckrun --check [代号,代号]     核对保存状态");
            Console.WriteLine("ckrun ark,speech python script.py   按原名提供凭据");
            Console.WriteLine("ckrun deepseek@工作 python script.py   按组名选择，不加 @组名 使用默认组");
            Console.WriteLine("ckrun --openai deepseek python script.py   单平台 OpenAI 兼容变量");
            Console.WriteLine("ckrun --anthropic deepseek 程序.exe   单平台 Anthropic 兼容变量");
            Console.WriteLine("订阅仅限获准工具与场景，自动化脚本请选择普通 API。");return 0;
        }
        try{
            if(args[0]=="--list"){
                foreach(var s in Site.List)Console.WriteLine("{0}  {1}  {2}  {3}  {4}",s.Id,s.Title,string.Join(",",s.Vars),s.Endpoint,s.Anth);
                return 0;
            }
            var values=Vault.Read();
            bool check=args[0]=="--check";
            string mode=args[0]=="--openai"?"openai":args[0]=="--anthropic"?"anthropic":"native";
            int n=mode!="native"||check?1:0;
            if(n>=args.Length&&!check)return 2;
            var sites=check&&args.Length==1?Site.List.Concat(Site.Stored(values.Keys).Where(s=>s.Profile!="")).ToArray():args[n].Split(',').Select(Site.Resolve).ToArray();
            if(sites.Any(s=>s==null)||(!check&&args.Length<n+2)||(check&&args.Length>2)){Console.Error.WriteLine("平台代号或命令有误，请查看 ckrun --help。");return 2;}
            if(check){
                foreach(var s in sites)Console.WriteLine("{0,-18} {1}",s.Selector,s.Vars.All(values.ContainsKey)?(s.Alias?"已关联共享凭据":"已保存"):"未保存");
                return sites.All(s=>s.Vars.All(values.ContainsKey))?0:1;
            }
            sites=sites.Select(s=>s.Bound(values)).ToArray();
            if(Site.Conflict(sites)){Console.Error.WriteLine("同一产品只能同时调用一组凭据，请使用代号@组名。");return 2;}
            if(mode!="native"&&(sites.Length!=1||(mode=="openai"?!sites[0].OpenAI:sites[0].Anth==""))){
                Console.Error.WriteLine("此模式只接受一个已列出该协议地址的平台，未启动程序。");return 2;
            }
            if(sites.Any(s=>!s.Vars.All(values.ContainsKey))){Console.Error.WriteLine("所选平台尚未保存，未启动程序。");return 3;}
            using(var p=Vault.Start(sites,args[n+1],args.Skip(n+2).ToArray(),values,mode)){p.WaitForExit();return p.ExitCode;}
        }catch(Exception){Console.Error.WriteLine("无法读取配置或启动目标，请核对当前账户、配置状态和本机程序路径。");return 4;}
    }
}
