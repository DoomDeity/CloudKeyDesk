using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Reflection;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Markup;
using System.Windows.Input;
using System.Windows.Interop;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using Path=System.IO.Path;

internal partial class Desk {
    internal Window w;
    internal Dictionary<string,PasswordBox> fields=new Dictionary<string,PasswordBox>();
    Dictionary<Site,TextBlock> status=new Dictionary<Site,TextBlock>();
    Dictionary<Site,CheckBox> picks=new Dictionary<Site,CheckBox>();
    Dictionary<Site,Button> removes=new Dictionary<Site,Button>();
    HashSet<string> saved=new HashSet<string>();
    bool healthy,manage;
    internal T Find<T>(string id) where T:FrameworkElement{return (T)w.FindName(id);}
    static Brush Color(string hex){return (Brush)new BrushConverter().ConvertFromString(hex);}
    static TextBlock Text(string value,double size,string shade,bool bold=false) {
        return new TextBlock{Text=value,FontSize=size,Foreground=Color(shade),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};
    }
    static Grid Card(StackPanel holder,double split){
        var g=new Grid();
        g.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(split,GridUnitType.Star)});
        g.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1-split,GridUnitType.Star)});
        holder.Children.Add(new Border{Background=Brushes.White,CornerRadius=new CornerRadius(9),BorderBrush=Color("#DAE4EF"),BorderThickness=new Thickness(1),Padding=new Thickness(17,12,17,12),Margin=new Thickness(0,0,0,9),Child=g});
        return g;
    }
    static Button Small(string label,string fg,string bg){
        return new Button{Content=label,Padding=new Thickness(9,4,9,4),Background=Color(bg),Foreground=Color(fg),FontSize=12,VerticalAlignment=VerticalAlignment.Center};
    }
    readonly List<Site> catalog=new List<Site>(Site.List.Where(s=>s.Id!="token"));
    internal readonly Site blank=Site.Blank();
    static int All {get{return Site.Groups.Length;}}
    readonly Dictionary<Site,Border> marks=new Dictionary<Site,Border>();
    readonly Dictionary<Site,Button> profileButtons=new Dictionary<Site,Button>();
    readonly Dictionary<Site,CheckBox> coding=new Dictionary<Site,CheckBox>();
    internal class Entry {
        internal StackPanel form,summary;
        internal Button change,remove,cancel;
        internal TextBox name,variable;
        internal TextBlock desc,env,title,number,heading,help;
        internal Button jump;
        internal List<TextBlock> labels=new List<TextBlock>();
        internal bool editing;
    }
    internal readonly Dictionary<Site,Entry> rows=new Dictionary<Site,Entry>();
    bool filling;
    bool DetailsChanged(Site s){
        var r=rows[s];
        return r.name!=null&&(r.name.Text.Trim()!=s.DisplayName||r.variable.Text.Trim()!=s.Variable);
    }
    bool Pending(Site s){return !s.Alias&&(s.Vars.Any(Has)||DetailsChanged(s));}
    bool HasDraft(){return catalog.Any(Pending);}
    void ResetDetails(Site s){
        var r=rows[s];if(r.name==null)return;
        filling=true;
        try{r.name.Text=s.DisplayName;r.variable.Text=s.Variable;}finally{filling=false;}
    }
    void Edit(Site s,bool editing){
        var r=rows[s];
        if(!Stored(s))return;
        r.editing=editing;
        if(!editing){
            foreach(var k in s.Vars)fields[k].Clear();
            ResetDetails(s);
        }
        Paint(s);Draft();
        if(editing){
            w.UpdateLayout();edits[s].BringIntoView();
            if(r.name!=null)r.name.Focus();else fields[s.Vars[0]].Focus();
            Notice(s.Id=="token"?"可以只改名称或变量名。密钥留空会保留原值。":"请填入新密钥，再点「一键加密保存」。取消修改会保留原值。");
        }else Notice("已取消本组修改，原密钥保留。");
    }
    TextBox Detail(StackPanel panel,Site site,string label,string example,bool variable){
        var caption=Text(label,12.5,"#354E6D",true);caption.Margin=new Thickness(0,0,0,4);panel.Children.Add(caption);
        var area=new Grid{Margin=new Thickness(0,0,0,7)};panel.Children.Add(area);
        var box=new TextBox{Height=34,MaxLength=variable?46:32,VerticalContentAlignment=VerticalAlignment.Center,
            Padding=new Thickness(7,1,7,1),BorderBrush=Color("#BCCBDC"),Background=Color("#F9FBFE"),ContextMenu=null};
        System.Windows.Automation.AutomationProperties.SetName(box,label);
        var tip=Text(example,13,"#63768D");tip.IsHitTestVisible=false;tip.Margin=new Thickness(10,0,6,0);
        area.Children.Add(box);area.Children.Add(tip);
        DataObject.AddPastingHandler(box,delegate(object o,DataObjectPastingEventArgs e){e.CancelCommand();Notice("名称和变量名会直接显示，请手动输入。密钥只能粘贴到下方隐藏框。",true);});
        if(variable){InputMethod.SetIsInputMethodEnabled(box,false);box.CharacterCasing=CharacterCasing.Upper;}
        box.TextChanged+=delegate{tip.Visibility=box.Text.Length==0?Visibility.Visible:Visibility.Collapsed;if(!filling){Paint(site);Draft();}};
        return box;
    }
    void State(Site s,bool ok){
        if(s.Alias)return;
        var r=rows[s];
        bool locked=ok&&!r.editing;
        profileButtons[s].Visibility=locked||s.Id=="token"?Visibility.Collapsed:Visibility.Visible;
        r.form.Visibility=locked?Visibility.Collapsed:Visibility.Visible;
        r.form.IsEnabled=healthy&&!locked;
        r.summary.Visibility=locked?Visibility.Visible:Visibility.Collapsed;
        for(int j=0;j<r.labels.Count;j++)
            r.labels[j].Text=(ok&&r.editing?(s.Id=="token"?"新密钥（留空保留原值）":"新 "+s.Label(j)):s.Label(j));
        r.cancel.Visibility=ok&&r.editing?Visibility.Visible:Visibility.Collapsed;
        r.title.Text=(s.Profile==""?"默认组":"组名  ·  "+s.Profile)+(ok&&r.editing?"  ·  修改中":"");
        if(s.Id=="token"){
            r.heading.Text=s.NewToken?"自定义 API Key / Token":s.DisplayName==""?"自定义凭据":s.DisplayName;
            r.title.Text=s.NewToken?"添加自定义凭据":("调用代号  ·  "+s.Selector+(r.editing?"  ·  修改中":""));
            r.help.Text=s.NewToken?s.Hint:"只改名称或变量名时，无需重填密钥。添加其他凭据请使用末尾的空白行。";
        }
        r.desc.Text=s.Id=="token"?"变量名  ·  "+s.EnvNames[0]:
            s.Id=="iam"?"AK 和 SK 已成对保存":s.Vars.Length>1?"已保存全部 "+s.Vars.Length+" 项凭据":"密钥已加密保存";
        if(r.env!=null)r.env.Text=String.Join("   +   ",s.EnvNames);
        ((TextBlock)picks[s].Content).Text=s.Caption+"\n"+s.Selector;
    }
    bool Stored(Site s){return !s.Alias&&s.Vars.All(saved.Contains);}
    internal Site AddNamed(Site template,string label){
        if((!Site.ValidName(label)&&!(template.Id=="token"&&Site.CustomName(label)))||(template.Id=="token"&&label.EndsWith("_TOKEN")&&!Site.CustomName(label))||catalog.Any(s=>!s.NewToken&&s.Id==template.Id&&s.Profile==label))return null;
        return Insert(template.Named(label));
    }
    Site Insert(Site entry){
        int pos=entry.Id=="token"?catalog.IndexOf(blank):catalog.FindLastIndex(s=>s.Id==entry.Id)+1;catalog.Insert(pos,entry);
        Row(entry,Array.FindIndex(Site.List,s=>s.Id==entry.Id)+1);
        foreach(var b in new[]{edits[entry],uses[entry]}){
            var panel=(StackPanel)b.Parent;panel.Children.Remove(b);panel.Children.Insert(pos,b);
        }
        return entry;
    }
    void DropRow(Site s){
        if(s.Profile==""&&s.Id!="token"||s.NewToken)return;
        Find<StackPanel>("Rows").Children.Remove(edits[s]);Find<StackPanel>("Tools").Children.Remove(uses[s]);
        foreach(var k in s.Vars)fields[k].Clear();
        foreach(var k in s.Vars)fields.Remove(k);
        rows.Remove(s);catalog.Remove(s);edits.Remove(s);uses.Remove(s);marks.Remove(s);status.Remove(s);
        picks.Remove(s);removes.Remove(s);profileButtons.Remove(s);coding.Remove(s);
    }
    void EditProfile(Site parent){
        if(parent.Profile!=""&&!Stored(parent)){
            if(Pending(parent)&&!Confirm("丢弃本组未保存的输入？其他组不受影响。"))return;
            DropRow(parent);RenderFilter();Draft();return;
        }
        var p=new StackPanel{Margin=new Thickness(22,14,22,20)};
        var dlg=new Window{Owner=w,Title="新增密钥组 · "+parent.Title,Width=470,SizeToContent=SizeToContent.Height,ShowInTaskbar=false,ResizeMode=ResizeMode.NoResize,FontFamily=w.FontFamily,FontSize=14,WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=Color("#F5F8FC"),Content=p,Resources=w.Resources};
        p.Children.Add(Line(parent.Title+"  ·  新增一组",18,"#102C46",true));
        p.Children.Add(Line("只输入便于识别的组名，例如「工作」「个人」或「项目A」。名称会明文显示，切勿在此填写密钥。",14,"#81460A"));
        var name=new TextBox{Height=34,MaxLength=parent.Id=="token"?46:14,VerticalContentAlignment=VerticalAlignment.Center,Padding=new Thickness(7,1,7,1),ContextMenu=null};
        DataObject.AddPastingHandler(name,delegate(object o,DataObjectPastingEventArgs e){e.CancelCommand();});
        p.Children.Add(name);var warn=Line(parent.Id=="token"?"组名用于命令行选择，例如「工作」。新增后可另填显示名称和变量名。":"1–14 个汉字、英文字母、数字、短横线或下划线。");p.Children.Add(warn);
        p.Children.Add(Line("点击「新增」后在新行的隐藏框填写，最后统一保存。"));
        var foot=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
        var add=new Button{Content="新增",Background=Color("#0963CC"),Foreground=Brushes.White,IsDefault=true};
        foot.Children.Add(new Button{Content="取消",IsCancel=true,Margin=new Thickness(0,0,8,0)});foot.Children.Add(add);p.Children.Add(foot);
        Site created=null;
        add.Click+=delegate{
            created=AddNamed(parent,name.Text.Trim());
            if(created==null){warn.Foreground=Color("#B0392A");warn.Text="名称无效、重复或为保留字「默认」，请换一个组名。";return;}
            dlg.DialogResult=true;
        };
        dlg.Loaded+=delegate{name.Focus();};
        if(dlg.ShowDialog()!=true||created==null)return;
        Refresh();Filter(parent.Group);w.UpdateLayout();
        edits[created].BringIntoView();fields[created.Vars[0]].Focus();
        Notice("已新增「"+created.Profile+"」输入行，填写后请点击「一键加密保存」。");
    }
    void Paint(Site s){
        bool ok=Stored(s);
        bool linked=s.Alias&&catalog.Any(x=>x.Id==s.Source&&Stored(x));
        if(s.Alias){
            rows[s].jump.Content=(linked?"查看":"前往")+"「"+s.SourceTitle+"」"+(linked?"配置":"填写")+" →";
        }
        bool pending=Pending(s);
        State(s,ok);
        var badge=status[s];var card=edits[s];
        badge.Text=!healthy?"读取失败":pending?(ok?"待更新":"待保存"):ok?"✓  已保存":linked?"已关联":s.NewToken?"新建":s.Alias?"待关联":"未保存";
        badge.Foreground=(ok||pending)&&healthy?Brushes.White:Color(linked?"#09785D":"#60738B");
        marks[s].Background=Color(pending?"#A95211":ok?"#067657":linked?"#DBF3EB":"#EBF0F6");
        card.Background=Color(ok?"#F1FCF6":"#FFFFFF");
        card.BorderBrush=Color(pending?"#CD802A":ok?"#16A578":"#DAE4EF");
        card.BorderThickness=new Thickness(ok||pending?5:1,1,1,1);
        if(profileButtons.ContainsKey(s))profileButtons[s].Content=s.Profile!=""&&!ok?"取消新增":"＋ 新增一组";
    }
    int active=0;
    readonly List<Button> tabs=new List<Button>();
    readonly Dictionary<Site,Border> edits=new Dictionary<Site,Border>(),uses=new Dictionary<Site,Border>();
    static int SavedTab{get{return All+1;}}
    static int DraftsTab{get{return All+2;}}
    internal void Filter(int group){active=group;RenderFilter();}
    bool InTab(Site site,int tab){
        if(tab==SavedTab)return Stored(site);
        if(tab==DraftsTab)return Pending(site);
        return (tab==All||site.Group==tab)&&(!manage||Stored(site));
    }
    void RenderFilter(){
        if(manage&&active!=All&&!catalog.Any(s=>InTab(s,active)))active=All;
        if(!manage&&active==DraftsTab&&!HasDraft())active=All;
        int count=0;
        foreach(var s in catalog){
            bool match=InTab(s,active);
            edits[s].Visibility=match?Visibility.Visible:Visibility.Collapsed;
            uses[s].Visibility=match&&Stored(s)?Visibility.Visible:Visibility.Collapsed;
            if(match)count++;
        }
        for(int i=0;i<tabs.Count;i++){
            int total=catalog.Count(s=>InTab(s,i));
            string name=i==All?"全部":i==SavedTab?"已保存":i==DraftsTab?"待保存":Site.Groups[i];
            tabs[i].Content=name+" "+total;
            tabs[i].Visibility=(manage&&i>All||total==0&&i!=All&&active!=i)?Visibility.Collapsed:Visibility.Visible;
            bool on=i==active;
            tabs[i].Background=Color(on?"#115FBC":"#EEF3F8");tabs[i].Foreground=Color(on?"#FFFFFF":"#314E71");
        }
        Find<TextBlock>("Empty").Text=manage?"还没有保存的密钥。请先在「填写密钥」中添加。":"当前没有匹配的项目。";
        Find<TextBlock>("Empty").Visibility=count==0?Visibility.Visible:Visibility.Collapsed;
        Find<TextBlock>("Intro").Text=manage?"勾选密钥后可加密导出或批量删除。全选只作用于当前列表，切换分类保留已选项。":
            new[]{"通用模型与 MaaS 服务使用普通 API Key。编程套餐请到 Coding Plan。","多模型平台和模型社区。魔搭使用访问令牌，程序可将它用作 API Key。","这里只填套餐密钥。Codex、Claude Code 和 GitHub Copilot 的账号登录见下方指南。","共用密钥的服务可直接跳转到对应配置。","火山引擎、阿里云与腾讯云的云资源凭据。请用最小权限子账号，避免主账号密钥。","为其他工具设置自定义密钥和环境变量名。","按账号或工作空间分别保存。","搜索与网页读取服务。Serper 和 SerpApi 分别配置。","按社媒数据供应商分别配置。","仅填写接口密钥，勿填证券账号或交易密码。","两个自有服务分别保存。不会改写 WorkBuddy 的配置。","和风天气需同时提供 API Host。","配音、合成、转写与说话人识别。","图片生成、修图与图像处理接口。","视频精修、内容提取、时间线与批量渲染。","用于商品图与版式设计的工具。","数字人口播与形象合成。蝉镜（禅镜）需要同时填写 App ID 和 Secret Key。","按需填写，未使用的平台可留空。","已加密保存的密钥。点击修改可更新当前组。","即将保存以下输入。请核对平台和组名。"}[active];
        Find<Button>("Guide").Content=active==2?"编程工具登录与 MCP →":"MCP 与插件连接指南 →";
        Find<ScrollViewer>("Scroll").ScrollToTop();
        if(manage)SelectionChanged();
    }
    void Jump(string id){
        var entry=Site.Resolve(id);
        if(entry!=null&&entry.Alias)id=entry.Source;
        var source=catalog.Where(s=>s.Id==id).ToArray();
        var target=source.FirstOrDefault(Pending)??source.FirstOrDefault(Stored)??source.First();
        Filter(target.Group);w.UpdateLayout();edits[target].BringIntoView();
        if(!Stored(target))fields[target.Vars[0]].Focus();
        else Notice("已定位到 "+target.Caption+"，如需替换密钥请点击「修改」。");
    }
    internal static string GuideType(string id){
        switch(id){
            case "ticnote":return "连接";
            case "looki":return "连接";
            case "claude":return "连接";
            case "openai":return "MCP";
            case "gemini":return "MCP";
            case "deepgram":return "MCP";
            case "resend":return "MCP";
            case "alphavantage":return "MCP";
            case "tushare":return "MCP";
            case "qcc":return "MCP";
            case "ths":return "MCP";
            case "jin10":return "MCP";
            case "yicai":return "MCP";
            case "apify":return "MCP";
            case "lingzao":return "MCP";
            case "redfox":return "MCP";
            case "scrapecreators":return "MCP";
            case "perplexity":return "MCP";
            case "brave":return "MCP";
            case "firecrawl":return "MCP";
            case "exa":return "MCP";
            case "tavily":return "MCP";
            case "sgai":return "MCP";
            case "serpapi":return "MCP";
            case "jina":return "MCP";
            case "anysearch":return "MCP";
            case "feishu":return "MCP";
            case "notion":return "MCP";
            case "lexiang":return "MCP";
            case "ima":return "MCP";
            case "siyuan":return "MCP";
            case "getnote":return "MCP";
            case "aliyun":return "MCP";
            case "iam":return "MCP";
            case "figma":return "MCP";
            case "volc-vod":return "MCP";
            case "creatomate":return "MCP";
            case "shotstack":return "MCP";
            case "bibigpt":return "MCP";
            case "assembly":return "MCP";
            case "cartesia":return "MCP";
            case "fish":return "MCP";
            case "elevenlabs":return "MCP";
            case "luma":return "MCP";
            case "ltx":return "MCP";
            case "workrally":return "MCP";
            case "hifly":return "MCP";
            case "vidu":return "MCP";
            case "kling":return "MCP";
            case "libtv":return "MCP";
            case "runway":return "MCP";
            case "shanjian":case "chanjing":
            case "heygen":return "MCP";
            case "higgsfield":return "MCP";
            case "flova":return "MCP";
            case "ideogram":return "MCP";
            case "bfl":return "MCP";
            case "minimax-plan":return "MCP";
            case "glm-code":return "MCP";
            case "ark-agent":return "MCP";
            case "vercel-ai":return "MCP";
            case "groq":return "MCP";
            case "openrouter":return "MCP";
            case "modelscope":return "MCP";
            case "hf":return "MCP";
            case "replicate":return "MCP";
            case "fal":return "MCP";
            case "mistral":return "MCP";
            case "qianfan":return "MCP";
            case "bailian":return "MCP";
            case "minimax":return "MCP";
            default:return "";
        }
    }
    void OpenGuide(string id){
        var dlg=GuideWindow(id);dlg.Owner=w;dlg.ShowDialog();
    }
    internal void GoToApi(string id){
        if(manage)Switch(false);
        Jump(id);
    }
    void GuideRow(StackPanel parent,string title,string instructions,string link,string url,string apiId,Window dlg){

        var bar=new DockPanel();
        var open=Small(link+" ↗","#0B5CBA","#E7F2FE");
        open.ToolTip=url;open.Margin=new Thickness(12,0,0,0);open.Padding=new Thickness(12,8,12,8);
        open.Click+=delegate{
            try{Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
            catch{MessageBox.Show(Window.GetWindow(open),"浏览器未能打开，请检查默认浏览器设置。","打开教程");}
        };
        var buttons=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        DockPanel.SetDock(buttons,Dock.Right);buttons.Children.Add(open);bar.Children.Add(buttons);
        if(apiId!=""){
            var target=Site.Resolve(apiId);if(target.Alias)target=Site.Resolve(target.Source);
            var back=Small("配 API →","#09594E","#DEF4EE");
            back.Margin=new Thickness(12,5,0,0);back.Tag=apiId;
            back.ToolTip="转到「"+Site.Groups[target.Group]+"」的 "+target.Title;
            back.Click+=delegate{dlg.Close();GoToApi(apiId);};
            buttons.Children.Add(back);
        }
        var body=new StackPanel();var caption=Text(title,14,"#143752",true);
        caption.TextWrapping=TextWrapping.Wrap;body.Children.Add(caption);
        var p=Text(instructions,13,"#3F5772");p.TextWrapping=TextWrapping.Wrap;p.TextTrimming=TextTrimming.None;
        p.Margin=new Thickness(0,5,0,0);body.Children.Add(p);bar.Children.Add(body);
        parent.Children.Add(new Border{Child=bar,Background=Brushes.White,Padding=new Thickness(14,10,14,10),Margin=new Thickness(0,0,0,7),CornerRadius=new CornerRadius(7)});
    }
    internal Window GuideWindow(string initial=""){
        var root=new DockPanel{Margin=new Thickness(18,16,18,16),Background=Color("#F2F6FB")};
        var dlg=new Window{Title="MCP 与插件连接指南  ·  本机 API 密钥助手",Width=Math.Min(785,SystemParameters.WorkArea.Width-30),
            Height=Math.Min(795,SystemParameters.WorkArea.Height-48),MinWidth=490,MinHeight=380,WindowStartupLocation=WindowStartupLocation.CenterOwner,
            Resources=w.Resources,FontFamily=w.FontFamily,FontSize=14,Background=Color("#F2F6FB"),Content=root,ShowInTaskbar=false};
        var header=new StackPanel();DockPanel.SetDock(header,Dock.Top);root.Children.Add(header);
        header.Children.Add(Text("MCP 与插件连接指南",20,"#122E4B",true));
        header.Children.Add(Line("「配 API」返回助手填写凭据。「MCP 说明」打开接入资料。不同方式可能需要单独授权。",13));
        var close=Small("返回密钥助手","#FFFFFF","#0D60BC");close.IsCancel=true;close.HorizontalAlignment=HorizontalAlignment.Right;
        close.Padding=new Thickness(17,8,17,8);close.Margin=new Thickness(0,8,0,0);DockPanel.SetDock(close,Dock.Bottom);root.Children.Add(close);
        var list=new StackPanel{Margin=new Thickness(0,0,7,0)};
        root.Children.Add(new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Content=list});
        var categories=new[]{"全部分类","模型与 MaaS","模型平台","Coding Plan","图片","视频","数字人","语音","剪辑","设计","云平台凭据","笔记与知识库","搜索与网页","社媒数据","金融与企业","邮件与天气","开发文档","编程工具登录","插件与本机工具","创作平台官网"};
        int mcpEnd=Array.IndexOf(categories,"开发文档");
        var filters=new DockPanel{Margin=new Thickness(0,8,0,9)};header.Children.Add(filters);
        var choose=new ComboBox{ItemsSource=categories,SelectedIndex=0,Width=148,Height=32,VerticalContentAlignment=VerticalAlignment.Center};
        System.Windows.Automation.AutomationProperties.SetName(choose,"按用途筛选连接方式");
        filters.Children.Add(choose);
        var both=new CheckBox{Content="仅双入口",VerticalAlignment=VerticalAlignment.Center,VerticalContentAlignment=VerticalAlignment.Center,Margin=new Thickness(9,0,6,0)};
        DockPanel.SetDock(both,Dock.Right);filters.Children.Add(both);
        var clear=Small("重置","#155997","#DFEBF9");DockPanel.SetDock(clear,Dock.Right);filters.Children.Add(clear);
        var label=Text("平台",13,"#405771");label.Margin=new Thickness(8,0,5,0);filters.Children.Add(label);
        var query=new TextBox{Height=32,Padding=new Thickness(5,0,5,0),VerticalContentAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,6,0),MaxLength=48};
        System.Windows.Automation.AutomationProperties.SetName(query,"按平台名称搜索，勿输入密钥");
        query.ToolTip="输入平台名称或调用代号，切勿输入凭据。";filters.Children.Add(query);
        var summary=Text("",13,"#405771",true);summary.Margin=new Thickness(0,0,0,6);header.Children.Add(summary);
        var cards=new Dictionary<Border,Tuple<int,string,string>>();
        var headings=new Dictionary<int,TextBlock>();
        Action<int,string,string,string,string,string> add=(i,id,t,auth,h,u)=>{
            if(!headings.ContainsKey(i)){
                var title=Line((i<=mcpEnd?"MCP  /  ":"")+categories[i],15,"#126D63",true);
                headings.Add(i,title);list.Children.Add(title);
            }
            GuideRow(list,t+"  ·  "+auth,h,i<=mcpEnd?"MCP 说明":i<categories.Length-1?"使用说明":"官网",u,id,dlg);
            var card=(Border)list.Children[list.Children.Count-1];
            cards[card]=Tuple.Create(i,id,t+" "+id+(id==""?"":" "+Site.Resolve(id).Title));
            if(initial!=""&&initial==id&&query.Text=="")query.Text=t;
        };
        add(1,"minimax","MiniMax","API Key","按官方 MCP 文档配置 API Key 与地域，支持配音、图像及视频生成。","https://github.com/MiniMax-AI/MiniMax-MCP");
        add(1,"bailian","阿里云百炼","百炼 API Key","One Key 服务可用百炼普通密钥，其他服务按需开通。请勿填入编程或订阅专属 Key。","https://help.aliyun.com/zh/model-studio/mcp-introduction");
        add(1,"qianfan","百度千帆 · 百度搜索","千帆 API Key","在客户端配置百度搜索远程 MCP，使用有相应权限的千帆 API Key。","https://cloud.baidu.com/doc/qianfan/s/nmweljpt3");
        add(1,"mistral","Mistral Studio","API Key","按工作区授权，核对智能体可访问的 Studio 资源。","https://docs.mistral.ai/resources/mcp");
        add(2,"fal","fal.ai","OAuth 登录","生成素材选模型生成服务 mcp.fal.ai/mcp-relay。确认价格和上传范围。SDK 使用 FAL_KEY。","https://fal.ai/docs/documentation/setting-up/mcp");
        add(2,"replicate","Replicate","按连接方式授权","用官方托管服务或自托管。REST API Token 入口在「模型平台」。","https://replicate.com/docs/reference/mcp/");
        add(2,"hf","Hugging Face","账号授权","在 MCP 设置页选择模型、数据集和论文等工具，按客户端指引连接。","https://huggingface.co/mcp");
        add(2,"modelscope","魔搭 ModelScope","Access Token","选用魔搭社区官方 MCP，按说明提供访问令牌。第三方托管服务可能另有要求。","https://modelscope.cn/mcp/servers/%40modelscope/modelscope-mcp-server");
        add(2,"openrouter","OpenRouter","按工具授权","可查询模型、价格、评测和文档，并按服务权限进行推理测试。","https://openrouter.ai/blog/announcements/openrouter-mcp-server/");
        add(2,"groq","GroqCloud","API Key","按 Groq 官方 MCP 仓库说明配置 GROQ_API_KEY。","https://github.com/groq/groq-mcp-server");
        add(2,"vercel-ai","Vercel AI Gateway","账号授权","通过 Vercel MCP 调用 AI Gateway 模型时，请核对计费团队。","https://vercel.com/changelog/vercel-mcp-can-now-run-ai-gateway-models");
        add(3,"ark-agent","火山方舟 · Agent Plan","套餐专属 Key","适用于方舟图像、视频生成 MCP。请使用 Agent Plan 专属 Key，勿用方舟普通 Key。","https://docs.volcengine.com/docs/agent-toolkit/cli-and-mcp?lang=zh");
        add(3,"glm-code","智谱 GLM · Coding Plan","套餐授权","联网搜索 MCP 使用有对应权益的编程套餐密钥。团队账号先核对权限。","https://docs.bigmodel.cn/cn/coding-plan/mcp/search-mcp-server");
        add(3,"minimax-plan","MiniMax · 编程套餐","套餐授权","编程套餐的搜索、视觉工具按地区和套餐权益配置。影音生成请看普通 MiniMax 接口。","https://github.com/MiniMax-AI/MiniMax-Coding-Plan-MCP");
        add(4,"","醒图专业版","本机连接器","在支持 STDIO 的客户端配置 retouchpro-mcp，先用照片副本验证。","https://www.npmjs.com/package/@hypic/retouchpro-mcp");
        add(4,"bfl","FLUX · Black Forest Labs","账号授权","连接官方图像工具后选择计费组织。开发者 API 的密钥另行配置。","https://help.bfl.ai/articles/2286461195-what-is-the-flux-mcp");
        add(4,"ideogram","Ideogram","账号授权","用工作区账号连接官方 MCP，消耗对应工作区额度。","https://developer.ideogram.ai/ideogram-api/mcp-server");
        add(5,"","TapNow","浏览器登录","添加 TapNow MCP 后登录并授权画布访问，无需另填 API Key。","https://www.tapnow.ai/zh/mcp");
        add(5,"flova","Flova","浏览器授权","按 Flova 的 MCP 或 CLI 流程授权创意空间。Agent Key 另有独立入口。","https://www.flova.ai/en/docs/features/integrations/creative-space/");
        add(5,"higgsfield","Higgsfield","OAuth 登录","用账号授权 MCP。开发者 API 的 ID 与 Secret 只供直连。","https://higgsfield.ai/creator-hub/help-center/integrations/what-is-higgsfield-mcp");
        add(5,"runway","Runway","账号授权","生成媒体选择 mcp.runwayml.com。Runway Dev MCP 用于查询任务、路由和文档，二者分开。","https://docs.dev.runwayml.com/guides/mcp/");
        add(5,"libtv","LibTV","OAuth 登录","按官方插件说明添加远程 MCP，通过浏览器授权。直接使用 Skill 时可选 Access Key。","https://github.com/liblib-ai/marketplace");
        add(5,"kling","可灵 Kling","账号授权","按账号所在地区选择可用的可灵 MCP。国内开发者接口另用同一应用的 AK / SK。","https://kling.ai/app/mcp/guide");
        add(5,"vidu","Vidu","API Key","按 Vidu 教程配置本地 MCP 服务，核对密钥所属站点、接口权限和额度。","https://platform.vidu.com/docs/api-reference/other-documentation/mcp/mcp-guide");
        add(5,"workrally","腾讯 WorkRally","CLI 连接 MCP","官方 CLI 可调用 WorkRally MCP 工具。按 CLI 说明配置密钥，未确认可直接粘贴的通用远程地址。","https://github.com/Tencent/workrally/");
        add(5,"ltx","LTX","浏览器授权","通过官方托管 MCP 登录并选择计费组织。继续使用开发者接口时单独配置 LTX Key。","https://github.com/Lightricks/ltx-cursor-plugin");
        add(5,"luma","Luma","OAuth 或 API Key","按客户端能力选择登录授权或密钥方式，确认工作区及生成费用。","https://lumalabs.ai/mcp");
        add(6,"heygen","HeyGen","OAuth 登录","添加远程连接器并登录 HeyGen，MCP 无需另填平台 Key。","https://developers.heygen.com/docs/mcp");
        add(6,"hifly","飞影数字人","OAuth 或 Token","在助手里连接飞影，选账号授权或按官方要求使用接口令牌。","https://hifly.cc/study/vocation/all/codex-hifly-mcp.html");
        add(6,"shanjian","闪剪 AI","WorkBuddy 连接器","在 WorkBuddy 连接器中搜索「闪剪」，按提示登录闪剪授权。若账号未显示该入口，可在助手中单独配置开放平台 API Key。","https://news.mydrivers.com/1/1172/1172704.htm");
        add(6,"chanjing","蝉镜 AI","App ID 和 Secret","远程 MCP 按官方说明配置 X-Chanjing-App-Id 和 X-Chanjing-App-Secret。使用本地 Stdio 时将两项分别映射为 APP_ID 和 APP_SECRET，勿分享带密钥的 URL。","https://doc.chanjing.cc/mcp/mcp-server.html");
        add(7,"elevenlabs","ElevenLabs","API Key","在「语音」保存密钥，按官方 MCP 说明向连接器提供 ELEVENLABS_API_KEY。","https://github.com/elevenlabs/elevenlabs-mcp");
        add(7,"fish","Fish Audio","OAuth 登录","用 Fish Audio 账号授权 MCP。API 直连另用 FISH_API_KEY。","https://docs.fish.audio/overview/mcp");
        add(7,"cartesia","Cartesia","登录或 API Key","托管服务使用账号登录。本地运行时按官方包说明配置密钥。","https://www.cartesia.ai/mcp");
        add(7,"assembly","AssemblyAI","OAuth 或 API Key","语音转写与分析使用 mcp.assemblyai.com/mcp，文档查询服务另列在官方说明中。","https://www.assemblyai.com/changelog");
        add(8,"","剪映","本机客户端","按官网配置剪映 MCP，在本机登录剪映，先核对草稿读取范围。","https://www.jianying.com/?page=mcp&tab=other");
        add(8,"bibigpt","BibiGPT","OAuth 或 Token","用于音视频摘要。支持网页登录的客户端可授权，其他客户端可按文档设置 API Token。","https://bibigpt.co/en/agent");
        add(8,"shotstack","Shotstack","OAuth 或 API Key","连接远程剪辑工具。请核对沙盒和正式环境，正式渲染可能收费。","https://shotstack.io/docs/guide/agents/mcp-server/");
        add(8,"creatomate","Creatomate","浏览器授权","托管 MCP 登录后按提示选择项目。REST 接口单独使用项目 API Key。","https://creatomate.com/docs/fundamentals/getting-started/mcp-integration");
        add(8,"volc-vod","火山点播 · 云剪辑","AK / SK","通过 VOD MCP 配置火山引擎凭据，可按需启用剪辑工具。","https://docs.volcengine.com/docs/video-on-demand/vod-mcp-integration-guide?lang=en");
        add(9,"figma","Figma","账号授权","连接设计文件时按客户端提示授权。独立 REST API 令牌仅用于自有接口调用。","https://developers.figma.com/docs/figma-mcp-server/remote-server-installation/");
        add(9,"","Canva","账号授权","在支持的客户端中登录 Canva，核对团队及设计访问范围，勿复制网页登录凭证。","https://www.canva.com/resources/connect-canva-to-ai-agent/");
        add(10,"iam","火山引擎 · 通用云服务","OAuth 或本机配置","远程服务使用账号授权。本机 ve mcp 使用自身配置，是否需要 AK/SK 取决于本地配置。","https://docs.volcengine.com/docs/agent-toolkit/cli-and-mcp?lang=zh");
        add(10,"aliyun","阿里云 OpenAPI","按部署方式授权","按阿里云官方说明选择配置文件等凭据来源。不要向客户端提供主账号密钥。","https://github.com/aliyun/alibabacloud-api-mcp-server/blob/main/README-EN.md");
        add(11,"","Plaud","账号授权","按区域选择连接器，使用录音所属账号登录，只授权必要的笔记范围。","https://support.plaud.ai/hc/en-us/articles/57751078986265-Plaud-MCP");
        add(11,"getnote","得到大脑","应用凭据","按服务端指引配置 MCP。开发者 OpenAPI 使用同一应用的 API Key 和 Client ID。","https://doc.biji.com/docs/FmYfw0yXsiXdTtkVzhLcuX8lnxd");
        add(11,"siyuan","思源笔记","实例授权","支持内置 MCP 的版本使用实例的 /mcp 路径，按版本配置 API Token 等授权。请核对工作空间。","https://github.com/siyuan-note/siyuan/issues/19867");
        add(11,"ima","腾讯 ima","按客户端授权","按客户端指引核对账号与授权。OpenAPI 使用 API Key 和 Client ID。","https://ima.qq.com/agent-interface");
        add(11,"lexiang","腾讯乐享","OAuth 或访问令牌","优先使用账号授权。选用访问令牌时核对企业、知识库和有效期。","https://developer.cloud.tencent.com/mcp/server/11802");
        add(11,"notion","Notion","OAuth 登录","官方托管 MCP 通过授权连接工作区。独立 API 令牌供自己的应用使用。","https://developers.notion.com/docs/mcp");
        add(11,"feishu","飞书 / Lark","应用或用户授权","使用官方 OpenAPI MCP，按所需操作授权应用或用户，仅开通必要工具。","https://github.com/larksuite/lark-openapi-mcp");
        add(12,"anysearch","AnySearch","API Key","使用官方 MCP 服务，按指引配置 ANYSEARCH_API_KEY。","https://github.com/anysearch-ai/anysearch-mcp-server");
        add(12,"jina","Jina AI","按接口授权","添加 mcp.jina.ai 服务，需鉴权时按官方说明提供 Jina Key。","https://docs.jina.ai/");
        add(12,"serpapi","SerpApi","API Key","按官方指南连接 SerpApi，勿把带凭据的完整配置地址发到聊天。","https://serpapi.com/integrations/mcp");
        add(12,"sgai","ScrapeGraphAI","API Key","使用官方托管 MCP，按说明在客户端的安全配置中提供开发者密钥。","https://scrapegraphai.com/blog/scrapegraphai-mcp-server");
        add(12,"tavily","Tavily","按客户端授权","按官方接入步骤选择远程或本地方式，避免分享含密钥的 URL。","https://docs.tavily.com/documentation/mcp");
        add(12,"exa","Exa","按服务授权","通过官方 MCP 搜索网页与代码。需要个人额度时按服务提示配置 API Key。","https://docs.exa.ai/reference/exa-mcp");
        add(12,"firecrawl","Firecrawl","账号或 API Key","连接官方服务以读取、提取和抓取网页。请先核对目标范围。","https://docs.firecrawl.dev/mcp-server");
        add(12,"brave","Brave Search","API Key","配置官方搜索服务，使用 Brave Search API 的订阅密钥。","https://github.com/brave/brave-search-mcp-server");
        add(12,"perplexity","Perplexity","API Key","按官方 MCP 配置 Perplexity 的 API Key，网页订阅登录单独管理。","https://github.com/perplexityai/modelcontextprotocol");
        add(13,"scrapecreators","ScrapeCreators","API Key","按 MCP 集成文档配置账号的开发者密钥。仅启用需要的数据服务。","https://docs.scrapecreators.com/integrations/mcp/");
        add(13,"redfox","红狐 RedFox","API Key","选择对应社媒平台的 MCP。官方支持本机标准输入输出或远程 HTTP 接入。","https://github.com/redfox-data/redfox-mcp");
        add(13,"lingzao","灵造 AI","API Key","按官方说明优先用请求头配置。不要转发带密钥的地址。","https://ai-mix.chuhaibang.com/open-api/mcp");
        add(13,"apify","Apify","OAuth 或 Token","官方远程服务可登录授权。本地方式使用限定权限的 API Token。","https://docs.apify.com/platform/integrations/mcp");
        add(14,"yicai","第一财经｜新1线·知城","API Key","按知城指南获取 MCP 配置。使用金融证券分组的知城密钥，不复制整段配置到密钥框。","https://www.datayicai.com/reports/mcp");
        add(14,"jin10","金十数据","MCP Token","在智能开放平台申请 MCP Token。仅当已确认凭据类型时才使用，不能默认复用其他产品的 Key。","https://mcp.jin10.com/app/doc.html");
        add(14,"ths","同花顺 iFinD","按产品授权","进入 iFinD MCP 服务核对金融数据权限和专用凭据。其他同花顺产品的密钥不保证通用。","https://mcp.51ifind.com/");
        add(14,"qcc","企查查","API Key","按目标客户端选择官方接入指南，确认智能体平台的 API Key 和使用权限。","https://agent.qcc.com/guide?platform=qianwen");
        add(14,"tushare","Tushare Pro","按账号配置","在个人中心查看 MCP 配置，切勿转发含 Token 的配置地址。","https://tushare.pro/document/1?doc_id=553");
        add(14,"alphavantage","Alpha Vantage","按服务授权","按官网配置金融数据访问权限。核对实时与历史数据的授权。","https://mcp.alphavantage.co/");
        add(15,"resend","Resend","OAuth 登录","用账号授权远程 MCP，确认允许的邮件操作。API 调用另用 Resend 密钥。","https://resend.com/docs/mcp-server");
        add(16,"deepgram","Deepgram · 文档查询","仅查开发文档","此 MCP 用于检索开发文档。语音转写和合成仍需使用 API 或 CLI。","https://developers.deepgram.com/developer-tools/agentic-tools");
        add(16,"openai","OpenAI · 开发文档","文档查询","官方 Docs MCP 用于查询开发文档。生成内容需另外使用 API。","https://developers.openai.com/learn/docs-mcp");
        add(16,"gemini","Gemini · 开发文档","文档查询","Gemini Docs MCP 提供文档检索，地址为 gemini-api-docs-mcp.dev。调用模型请使用项目密钥。","https://ai.google.dev/gemini-api/docs/api-key");
        add(17,"openai","Codex","账号登录或 API Key","在 Codex 中按需登录 ChatGPT 或使用 API。若选 API，可在「模型与 MaaS」保存 OpenAI 项目密钥。","https://developers.openai.com/codex/auth");
        add(17,"claude","Claude Code","账号登录或 API Key","订阅由 Claude Code 登录。使用独立 API 时保管 Anthropic Console 密钥。","https://code.claude.com/docs/en/authentication");
        add(17,"","GitHub Copilot","账号登录","在编辑器中登录已开通 Copilot 的 GitHub 账号，不要把个人令牌当作订阅密钥。","https://docs.github.com/en/copilot/how-tos/copilot-in-your-ide/set-up-copilot/install-copilot-extension");
        add(18,"looki","Looki","插件登录","选择账号所在地区的插件并在手机授权。开发者 API Key 另存于笔记与记忆。","https://www.looki.ai/blogs/news/looki-for-codex");
        add(18,"ticnote","TicNote","连接器或 Skill","在客户端选 TicNote 连接器授权。直连 API 或 Skill 时按官方说明配置。","https://www.ticnote.cn/zh/skill");
        add(18,"","美图秀秀与 Wink","客户端或 CLI","请按已安装工具的登录提示授权。美图开放平台和开拍密钥分别配置。","https://github.com/meitu/meitu-cli");
        add(19,"","花生 AI","网页","文案转视频。未核实独立密钥或官方 MCP，请从官网登录。","https://www.huasheng.cn/home");
        add(19,"","Nova AI","网页","山海星辰的短剧、漫剧和视频平台。独立 API 与 MCP 待确认。","https://nova.shanhaix.com/");
        add(19,"","TrackBox","网页","影视团队的 AI 工作台。独立 API 与 MCP 待确认。","https://trackboxai.com/");
        var none=Line("未找到符合条件的条目。请重置筛选，或缩短平台名称。",14,"#715325");
        list.Children.Add(none);
        Action update=delegate{
            var groups=new HashSet<int>();int mcp=0,other=0,dual=0;
            string term=query.Text.Trim().Replace("禅镜","蝉镜");
            foreach(var pair in cards){
                var item=pair.Value;
                bool show=(choose.SelectedIndex==0||choose.SelectedIndex==item.Item1)
                    &&(both.IsChecked!=true||(item.Item1<=mcpEnd&&item.Item2!=""))
                    &&item.Item3.IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0;
                pair.Key.Visibility=show?Visibility.Visible:Visibility.Collapsed;
                if(!show)continue;
                groups.Add(item.Item1);
                if(item.Item1<=mcpEnd){mcp++;if(item.Item2!="")dual++;}else other++;
            }
            foreach(var h in headings)h.Value.Visibility=groups.Contains(h.Key)?Visibility.Visible:Visibility.Collapsed;
            none.Visibility=groups.Count==0?Visibility.Visible:Visibility.Collapsed;
            summary.Text="MCP "+mcp+" 项（含双入口 "+dual+" 项）  ·  其他 "+other+" 项";
            ((ScrollViewer)root.Children[root.Children.Count-1]).ScrollToTop();
        };
        query.TextChanged+=delegate{update();};choose.SelectionChanged+=delegate{update();};
        both.Checked+=delegate{update();};both.Unchecked+=delegate{update();};
        clear.Click+=delegate{query.Clear();choose.SelectedIndex=0;both.IsChecked=false;};
        if(initial=="#coding")choose.SelectedItem="编程工具登录";
        if(initial=="#avatar")choose.SelectedItem="数字人";
        update();
        return dlg;
    }
    void SetUp(){
        Find<Button>("SelectScope").Click+=delegate{ToggleScope();};
        Find<Button>("Deselect").Click+=delegate{SelectRows(Selected(),false);};
        Find<Button>("DeleteSelected").Click+=delegate{DeleteWithConfirmation(Selected());};
        Find<Button>("ExportSelected").Click+=delegate{if(Selected().Length!=0)BackupDialog(true);};
        var tabPanel=Find<WrapPanel>("Tabs");
        foreach(var group in Site.Groups.Concat(new[]{"全部","已保存","待保存"})){
            int id=tabs.Count;
            var tab=Small(group+" "+Site.List.Count(s=>id==All||s.Group==id),"#234263","#E4ECF8");
            tab.FontSize=13;tab.Padding=new Thickness(8,6,8,6);tab.Margin=new Thickness(0,0,4,4);
            tab.Click+=delegate{Filter(id);};
            tabs.Add(tab);
        }
        foreach(int index in new[]{All,0,1,2,13,3,16,12,14,15,4,6,7,8,9,10,11,5,SavedTab,DraftsTab}){
            tabPanel.Children.Add(tabs[index]);
        }
    }
    void ErrorAt(Site site,string key,string msg){
        Filter(site.Group);fields[key].BringIntoView();fields[key].Focus();Notice(msg,true);
    }
    void Row(Site site,int no) {
        var g=Card(Find<StackPanel>("Rows"),.57);
        edits[site]=(Border)g.Parent;
        var left=new StackPanel{VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,15,0)};
        g.Children.Add(left);
        var head=new WrapPanel{Orientation=Orientation.Horizontal};
        var r=new Entry();rows[site]=r;
        r.number=Text(no.ToString("00")+"   ",14,"#1972CB",true);head.Children.Add(r.number);
        r.heading=Text(site.Title,17,"#132C48",true);head.Children.Add(r.heading);
        var badge=Text("",12.5,"#64748B",true);
        var pill=new Border{Child=badge,Padding=new Thickness(9,3,9,3),Margin=new Thickness(9,0,0,0),CornerRadius=new CornerRadius(5)};
        status[site]=badge;marks[site]=pill;head.Children.Add(pill);left.Children.Add(head);
        var how=GuideType(site.Id);
        if(how!=""){
            var guide=Small(new[]{"openai","gemini","deepgram"}.Contains(site.Id)?"文档 MCP →":how+" 方式 →","#085B58","#DDF4EF");
            guide.Tag=site.Id;guide.Margin=new Thickness(8,1,0,1);guide.Padding=new Thickness(7,3,7,3);
            guide.ToolTip="查看 "+site.Title+" 的其他接入方式";
            guide.Click+=delegate{OpenGuide(site.Id);};head.Children.Add(guide);
        }
        var caps=Text(site.Group==2?"订阅套餐  ·  请按授权范围使用":site.Group==4?site.Tags:site.Tags.Replace(" ","  /  "),12,"#147B72",true);caps.Margin=new Thickness(0,3,0,0);left.Children.Add(caps);
        var hint=r.help=Text(site.Hint,12.5,"#3F5772");
        hint.TextWrapping=TextWrapping.Wrap;hint.TextTrimming=TextTrimming.None;hint.Margin=new Thickness(0,4,0,6);left.Children.Add(hint);
        var link=new DockPanel();if(site.Url=="")link.Visibility=Visibility.Collapsed;
        var go=Small(site.Id=="looki"?"国际站密钥 ↗":site.Endpoint.StartsWith("原始变量")?"平台入口 ↗":"打开控制台 ↗","#095CB8","#EAF3FF");go.ToolTip=site.Url;
        go.Click+=delegate{try{Process.Start(new ProcessStartInfo(site.Url){UseShellExecute=true});}catch{Notice("无法打开浏览器，请核对默认浏览器设置。",true);}};
        link.Children.Add(go);
        var doc=Small("使用说明 ↗","#2F638C","#F0F5FA");doc.Margin=new Thickness(5,0,0,0);
        doc.ToolTip=site.Docs;doc.Click+=delegate{try{Process.Start(new ProcessStartInfo(site.Docs){UseShellExecute=true});}catch{Notice("无法打开文档，请检查浏览器设置。",true);}};
        if(site.Docs!=site.Url)link.Children.Add(doc);
        var addr=Text(site.Url,11.5,"#516981");addr.Margin=new Thickness(8,0,0,0);addr.ToolTip=site.Url;link.Children.Add(addr);left.Children.Add(link);
        var right=new Grid{VerticalAlignment=VerticalAlignment.Center};
        var creds=new StackPanel{VerticalAlignment=VerticalAlignment.Center};Grid.SetColumn(creds,1);g.Children.Add(creds);
        if(!site.Alias){
            var profile=new DockPanel{Margin=new Thickness(0,0,0,5)};
            var more=Small("＋ 新增一组","#1259A4","#E4F0FD");profileButtons[site]=more;more.Click+=delegate{EditProfile(site);};
            DockPanel.SetDock(more,Dock.Right);profile.Children.Add(more);
            r.cancel=Small("取消修改","#365271","#E6EDF5");r.cancel.Margin=new Thickness(0,0,5,0);
            r.cancel.Click+=delegate{Edit(site,false);};DockPanel.SetDock(r.cancel,Dock.Right);profile.Children.Add(r.cancel);
            r.title=Text("",13,"#154765",true);r.title.TextWrapping=TextWrapping.Wrap;profile.Children.Add(r.title);creds.Children.Add(profile);
            r.summary=new StackPanel();creds.Children.Add(r.summary);
            r.desc=Text("",13,"#176452",true);r.desc.TextWrapping=TextWrapping.Wrap;
            r.desc.Margin=new Thickness(0,0,0,7);r.summary.Children.Add(r.desc);
            var actions=new StackPanel{Orientation=Orientation.Horizontal};
            r.change=Small("修改","#FFFFFF","#1061B5");
            r.remove=Small("删除","#A23B2E","#FCEAE5");r.remove.Margin=new Thickness(8,0,0,0);
            r.change.Padding=r.remove.Padding=new Thickness(18,5,18,5);
            r.change.Click+=delegate{Edit(site,true);};r.remove.Click+=delegate{Remove(site);};
            r.remove.ToolTip="仅从助手删除这组凭据，不修改来源";
            actions.Children.Add(r.change);actions.Children.Add(r.remove);
            var another=Small("＋ 新增一组","#1259A4","#E0EEFC");
            another.Padding=new Thickness(12,5,12,5);another.Margin=new Thickness(8,0,0,0);
            another.Click+=delegate{EditProfile(site);};if(site.Id!="token")actions.Children.Add(another);
            r.summary.Children.Add(actions);
            r.form=new StackPanel();creds.Children.Add(r.form);
            if(site.Id=="token"){
                var pair=new Grid();
                pair.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(45,GridUnitType.Star)});
                pair.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(55,GridUnitType.Star)});
                var identity=new StackPanel{Margin=new Thickness(0,0,6,0)};
                var assign=new StackPanel{Margin=new Thickness(4,0,0,0)};
                Grid.SetColumn(assign,1);pair.Children.Add(identity);pair.Children.Add(assign);r.form.Children.Add(pair);
                r.name=Detail(identity,site,"名称（明文显示）","例如  剪辑助手",false);
                r.variable=Detail(assign,site,"环境变量名（可选）",site.Fallback,true);
                r.variable.ToolTip="留空使用 "+site.Fallback+"。名称和变量名会直接显示，均需手动输入。";
            }
            r.form.Children.Add(right);
        }else creds.Children.Add(right);
        if(site.Alias){
            var jump=r.jump=Small("前往配置 →","#095CB8","#EAF3FF");
            jump.Click+=delegate{Jump(site.Source);};right.Children.Add(jump);
        }
        if(!site.Alias)for(int j=0;j<site.Vars.Length;j++){
            string name=site.Vars[j];
            right.ColumnDefinitions.Add(new ColumnDefinition());
            var block=new StackPanel{Margin=new Thickness(j==0?0:5,0,j==site.Vars.Length-1?0:5,0)};
            Grid.SetColumn(block,j);right.Children.Add(block);
            string label=site.Label(j);
            var cap=Text(label,12.5,"#354E6D",true);r.labels.Add(cap);cap.ToolTip=label;cap.Margin=new Thickness(0,0,0,5);block.Children.Add(cap);
            var box=new PasswordBox{PasswordChar='●',ToolTip=site.Title+"  ·  "+label+"\n仅粘贴此项原值，输入隐藏。按 Tab 到下一项，全部完成后点击一键加密保存。",ContextMenu=null};
            System.Windows.Automation.AutomationProperties.SetName(box,site.Title+" "+label);
            InputMethod.SetIsInputMethodEnabled(box,false);
            box.PasswordChanged+=delegate{if(!manage){Paint(site);Draft();}};
            fields[name]=box;block.Children.Add(box);
            if(site.Id=="iam-key"){
                var access=Text("仅用于支持 IAM API Key 且已授权的接口。",12,"#536C86");
                access.Margin=new Thickness(0,4,0,0);block.Children.Add(access);
            }
        }
        var mg=Card(Find<StackPanel>("Tools"),.35);uses[site]=(Border)mg.Parent;
        var pick=new CheckBox{VerticalAlignment=VerticalAlignment.Center,VerticalContentAlignment=VerticalAlignment.Center,FontSize=14,FontWeight=FontWeights.SemiBold,Foreground=Color("#132C48")};
        pick.Content=Text(site.Caption+"\n"+site.Selector,13,"#132C48",true);((TextBlock)pick.Content).TextWrapping=TextWrapping.Wrap;
        var leftTools=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        picks[site]=pick;leftTools.Children.Add(pick);mg.Children.Add(leftTools);
        if(site.Id=="ark"){
            var plan=new CheckBox{IsEnabled=false,Content="使用方舟个人 Coding Plan 地址",FontSize=12,Margin=new Thickness(15,6,0,0),ToolTip="已订阅时勾选，仅限支持的工具。切换为 /api/coding/v3。"};
            coding[site]=plan;leftTools.Children.Add(plan);
        }
        pick.Checked+=delegate{if(coding.ContainsKey(site))coding[site].IsEnabled=true;SelectionChanged();};
        pick.Unchecked+=delegate{if(coding.ContainsKey(site)){coding[site].IsEnabled=false;coding[site].IsChecked=false;}SelectionChanged();};
        var panel=new DockPanel();Grid.SetColumn(panel,1);mg.Children.Add(panel);
        var rm=Small("删除","#A23B2E","#FFF0EB");removes[site]=rm;if(site.Alias)rm.Visibility=Visibility.Collapsed;
        rm.Click+=delegate{Remove(site);};DockPanel.SetDock(rm,Dock.Right);panel.Children.Add(rm);
        var lines=new StackPanel{Margin=new Thickness(6,0,8,0)};
        var vars=Text(String.Join("   +   ",site.EnvNames),14,"#0D5C9B",true);
        vars.FontFamily=new FontFamily("Consolas");vars.TextWrapping=TextWrapping.Wrap;
        r.env=vars;lines.Children.Add(vars);
        var end=Text((site.Id=="iam-key"?"方舟 · OpenAI   ":site.OpenAI?"OpenAI   ":"")+site.Endpoint+(site.Anth==""?"":"\nAnthropic   "+site.Anth),12.5,"#405A77");end.Margin=new Thickness(0,4,0,0);end.ToolTip=site.Endpoint;
        end.TextWrapping=TextWrapping.Wrap;lines.Children.Add(end);
        if(site.Id=="ark")coding[site].Checked+=delegate{end.Text="个人 Coding Plan   https://ark.cn-beijing.volces.com/api/coding/v3";end.ToolTip=end.Text;};
        if(site.Id=="ark")coding[site].Unchecked+=delegate{end.Text="OpenAI   "+site.Endpoint;end.ToolTip=end.Text;};
        if(site.OpenAI)lines.Children.Add(Text("原始模式另提供 "+site.BaseVar+(site.Id=="ark"?"（套餐为 ARK_CODE_BASE_URL）":""),12,"#517893"));
        panel.Children.Add(lines);
    }
    void Notice(string msg,bool error=false){
        var t=Find<TextBlock>("Status");t.Text=msg;t.Foreground=Color(error?"#AE342C":"#096C60");
    }
    bool Has(string k){using(var p=fields[k].SecurePassword)return p.Length>0;}
    void Draft(){
        if(!healthy)return;
        int n=catalog.Count(Pending);
        if(tabs.Count>DraftsTab){
            tabs[DraftsTab].Content="待保存 "+n;
            tabs[DraftsTab].Visibility=!manage&&(n>0||active==DraftsTab)?Visibility.Visible:Visibility.Collapsed;
        }
        Find<TextBlock>("Sub").Text="通常 1–3 秒。以「已保存」为准，失败或长时间无响应请关闭后重开核对。";
        Notice(n==0?"按需填写，勿填登录密码、验证码、星号或 Bearer 前缀。":"本次已填写 "+n+" 组，含其他分组。点击保存将一并写入。");
    }
    internal void Refresh(){
        try{
            var a=Vault.Read();saved=new HashSet<string>(a.Keys);healthy=true;
            var storedRows=Site.Stored(a.Keys);
            foreach(var row in storedRows.Where(s=>s.Profile!=""||s.Id=="token").OrderBy(s=>s.Id=="token"?a.Keys.ToList().IndexOf(s.Vars[0]):-1))
                if(!catalog.Any(s=>!s.NewToken&&s.Selector==row.Selector))Insert(row);
            int seq=Site.List.Length;
            foreach(var row in catalog.Where(s=>s.Id=="token"))rows[row].number.Text=(seq++).ToString("00")+"   ";
            foreach(var row in catalog.Where(s=>s.Id=="token")){
                if(row.NewToken)continue;
                bool dirty=DetailsChanged(row)&&(!Stored(row)||rows[row].editing);
                row.Bind(a);if(!dirty)ResetDetails(row);
            }
            a.Clear();
        }catch{healthy=false;saved.Clear();}
        int count=0;
        foreach(var s in catalog){
            bool ok=Stored(s);if(ok)count++;Paint(s);
            picks[s].IsEnabled=removes[s].IsEnabled=ok;if(!ok)picks[s].IsChecked=false;
        }
        Find<TextBlock>("Count").Text=healthy?"已保存 "+count+" 组":"无法读取配置";
        Find<Button>("Local").IsEnabled=Find<Button>("Save").IsEnabled=healthy;

        foreach(var f in fields.Values)f.IsEnabled=healthy;
        RenderFilter();
        if(!healthy)Notice("无法解密，已阻止写入。请使用原电脑和原 Windows 账户。",true);
        else if(manage&&HasDraft())Notice("仍有未保存输入。请先返回「填写密钥」页保存或清空。",true);
        else if(manage)SelectionChanged();
        else Draft();
    }
    void Switch(bool next){
        if(next!=manage){if(!next)SelectRows(Selected(),false);this.active=next?All:0;}
        manage=next;
        foreach(var id in new[]{"Input","Clear","Save","InputTools"})Find<FrameworkElement>(id).Visibility=next?Visibility.Collapsed:Visibility.Visible;
        foreach(var id in new[]{"Manage","Bulk","ExportSelected"})Find<FrameworkElement>(id).Visibility=next?Visibility.Visible:Visibility.Collapsed;
        foreach(var id in new[]{"Edit","Use"}){
            bool active=next==(id=="Use");var b=Find<Button>(id);
            b.Background=Color(active?"#FFFFFF":"#264767");b.Foreground=Color(active?"#124B8D":"#D2E6F8");
        }
        Find<ScrollViewer>("Scroll").ScrollToTop();
        Find<TextBlock>("Sub").Text=next?"保存和备份都不需要启动其他程序。":"通常 1–3 秒。以「已保存」为准，失败或长时间无响应请关闭后重开核对。";
        Refresh();
    }
    void Clear(bool justSaved=false){foreach(var f in fields.Values)f.Clear();
        foreach(var row in catalog.Where(x=>!x.NewToken&&x.Profile!=""&&!Stored(x)&&!justSaved).ToArray())DropRow(row);
        foreach(var s in catalog){rows[s].editing=false;ResetDetails(s);Paint(s);}
        if(!justSaved)RenderFilter();
    }
    bool Confirm(string prompt){return MessageBox.Show(w,prompt,"本机 API 密钥助手",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)==MessageBoxResult.Yes;}
    void EnsureRunner(){
        try{Install();}catch{
            Find<TextBlock>("Sub").Text="密钥已保存。命令行启动器未更新，请检查 bin 目录。";
        }
    }
    internal static void Install(){
        Directory.CreateDirectory(Path.GetDirectoryName(Vault.Runner));
        using(var data=Assembly.GetExecutingAssembly().GetManifestResourceStream("ckrun.exe"))
        using(var ms=new MemoryStream()){
            data.CopyTo(ms);
            var bytes=ms.ToArray();
            bool exists=File.Exists(Vault.Runner);
            if(exists){
                var old=File.ReadAllBytes(Vault.Runner);
                if(old.SequenceEqual(bytes))return;
                using(var sha=System.Security.Cryptography.SHA256.Create()){
                    string hash=BitConverter.ToString(sha.ComputeHash(old)).Replace("-","");
                    if(hash!="104B5D3498BB4FF6EA1224D4AC884DCA80ED60C1FE9A94B5E3C489BD5B343935"&&hash!="DA9AD9584B19A804AA462843CF97F7C84A72A291F6C31CBA2646344FC5DF7A78"&&hash!="44A9E344844FE5EA1D4148F83D985E4B66470A04DC4E0C2DDF03CEA6EDAAB2F3"&&hash!="292CE4F0F5B06095B2706E3CCAA13A0C10C0F083E85D3EF8C96DDA4D64B7C4BD"&&hash!="3D2E2BE9660D0DA9948C1025287FEC8C25E749F5B9C10306DCDFEAE062C2E4F6"&&hash!="BE8F31F4F1BDB01E1610BC99E7FD6424A770990969450BB6F050C60340E75CA7"&&hash!="AC693E8849D5929D0E4EE62CAC236EA3C31E10B2C3CE780DAAF81513FB3D2B00"&&hash!="B4673123BD97DA508565ABE839D564B19341C54ADB03204EAAFB6834DCB192D5"&&hash!="CCDC25CD60C5043FF1E3E78ED3F4BB3423E5E2A67625017A270C83D133111EC7"&&hash!="96B82FA1EAE99744F4AE54B552939C5853037C0245EDEC422DC096F5D10ACA4E"&&hash!="017EEA76EEBAF30BA2C8E6DFBA9EE7056ABB62B0C862E83069CB858DC181F903")throw new IOException();
                }
            }
            var temp=Vault.Runner+Guid.NewGuid().ToString("N")+".tmp";
            try{File.WriteAllBytes(temp,bytes);if(exists)File.Replace(temp,Vault.Runner,null);else File.Move(temp,Vault.Runner);}
            finally{if(File.Exists(temp))File.Delete(temp);}
        }
    }
    Site NewDestination(Dictionary<string,string> data,string label){
        var template=Site.Resolve("token");
        if(!data.ContainsKey(template.Vars[0]))return template;
        if(Site.ValidName(label)&&!label.EndsWith("_TOKEN")&&!data.ContainsKey(template.Named(label).Vars[0]))return template.Named(label);
        int count=2;
        while(data.ContainsKey(template.Named("自定义"+count).Vars[0]))count++;
        return template.Named("自定义"+count);
    }
    internal void Save(){
        try{
            var a=Vault.Read();
            if(!saved.SetEquals(a.Keys)){Notice("本地配置已变化，未写入。请重开助手核对。",true);return;}
            var updated=new List<string>();Site created=null;
            foreach(var s in catalog){
                if(!Pending(s))continue;
                var dest=s;
                if(Stored(s)&&!rows[s].editing){Notice("请点击「修改」后再更新已保存的密钥。",true);return;}
                if(s.Id=="token"){
                    var r=rows[s];var label=r.name.Text.Trim();var variable=r.variable.Text.Trim();
                    if(!Site.ValidLabel(label)||!Site.ValidVariable(variable)||(Site.Reserved(variable)&&variable!=s.Variable)){
                        Filter(s.Group);w.UpdateLayout();edits[s].BringIntoView();
                        if(!Site.ValidLabel(label)){r.name.Focus();Notice("名称支持文字、数字、空格和 _ - . ( ) （ ） ·，最多 32 字。整批未写入。",true);}
                        else{r.variable.Focus();Notice("变量名请留空，或用大写字母开头，以 _TOKEN 或 _API_KEY 结尾，不能占用内置变量。",true);}
                        return;
                    }
                    if(s.NewToken)dest=created=NewDestination(a,label);
                    if(label==""&&variable=="")a.Remove(dest.MetaKey);else a[dest.MetaKey]=label+"|"+variable;
                    if(!Has(s.Vars[0])){
                        if(a.ContainsKey(s.Vars[0]))continue;
                        ErrorAt(s,s.Vars[0],"请在名称下方的隐藏框填写 API Key 或 Token。整批未写入。");return;
                    }
                }
                if(!s.Vars.All(Has)){
                    if(s.Id=="iam"){
                        Filter(4);
                        Notice("若申请的是 API Key，请清掉下方误填值，改填上方单框。Access Key 才需要 AK 和 SK 成对填写。",true);
                        Find<TextBlock>("Sub").Text="本次未写入，所有输入仍保留。请先确保可从原处取回密钥，勿清空全部输入。";
                    }else ErrorAt(s,s.Vars.First(k=>!Has(k)),s.Title+" 需要填齐同组凭据，整批未写入。");
                    return;
                }
                if(a.ContainsKey(s.Vars[0]))updated.Add(s.Caption);
                for(int i=0;i<s.Vars.Length;i++){
                    string k=s.Vars[i];string v=fields[k].Password.Trim();
                    if(k.Split('@')[0]=="QWEATHER_API_HOST"&&!Site.ValidHost(v)){
                        ErrorAt(s,k,"请填写控制台提供的完整 API Host，仅含主机名，以 .qweatherapi.com 结尾。");return;
                    }
                    if(!Vault.Valid(v,k)){
                        ErrorAt(s,k,s.Title+" 的 "+s.Label(i)+" 格式异常，整批未写入。");return;
                    }
                    if(s.Mismatch(v)){ErrorAt(s,k,"密钥前缀与 "+s.Title+" 不匹配，请核对普通与订阅入口。");return;}
                    a[dest.Vars[i]]=v;
                }
            }
            if(!HasDraft()){Notice("没有待保存的更改。已保存的密钥请先点「修改」。",true);return;}
            if(Vault.Duplicates(a)){
                var dupFields=Vault.DuplicateFields(a);
                if(created!=null&&dupFields.Contains(created.Vars[0])){ErrorAt(blank,blank.Vars[0],"这把密钥与其他项目重复，请核对。整批未写入。");return;}
                var dup=catalog.First(s=>!s.Alias&&s.Vars.Any(k=>Has(k)&&dupFields.Contains(k)));
                ErrorAt(dup,dup.Vars.First(Has),dup.Caption+" 与其他组重复，请核对。整批未写入。");return;
            }
            if(a.ContainsKey("ZHIPUAI_API_KEY")&&a.ContainsKey("GLM_CODING_API_KEY")&&a["ZHIPUAI_API_KEY"]==a["GLM_CODING_API_KEY"]&&(Has("ZHIPUAI_API_KEY")||Has("GLM_CODING_API_KEY"))&&!Confirm("智谱标准与个人套餐使用了相同的值。仅历史兼容 Key 适用，调用标准端点可能扣余额。确认是历史兼容 Key 并继续？"))return;
            if(updated.Count>0&&!Confirm("即将替换下列平台在本机的旧值，旧值无法从助手恢复。\n\n"+String.Join("、",updated)+"\n\n是否继续保存本次全部输入？"))return;
            Vault.Write(a);Clear(true);Refresh();
            if(healthy&&saved.SetEquals(a.Keys)&&Vault.Read().All(p=>a[p.Key]==p.Value)){
                if(created!=null&&(active==5||active==All)){
                    Filter(5);w.UpdateLayout();edits[blank].BringIntoView();
                }
                Notice(created==null?"已加密保存并回读核对。请到「密钥管理」使用。":"已保存自定义凭据，可在末尾的空白行继续添加。");
                Find<TextBlock>("Sub").Text="已保存仅代表本机可读取，未联网验证授权或额度。";
                EnsureRunner();
            }else Notice("写入后无法确认状态，请关闭再重开核对。",true);
            a.Clear();
        }catch{Notice("保存失败。请检查数据目录写入权限，重开后核对状态。",true);}
    }
    void Remove(Site s){DeleteWithConfirmation(new[]{s});}
    internal Desk(){
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Frame.xaml"))w=(Window)XamlReader.Load(stream);
        w.Title="本机 API 密钥助手 2.6.3  ·  "+Environment.MachineName+"  |  保存与调用";
        w.Width=Math.Min(w.Width,SystemParameters.WorkArea.Width-18);w.Height=Math.Min(w.Height,SystemParameters.WorkArea.Height-16);
        Find<TextBlock>("Device").Text="本机  ·  "+Environment.MachineName+"  /  "+Environment.UserName+"  ·  Windows 账户加密";
        catalog.Add(blank);SetUp();int i=0;foreach(var s in catalog)Row(s,++i);
        Find<Button>("Local").Click+=delegate{PickLocal();};
        Find<Button>("Guide").Click+=delegate{OpenGuide(active==2?"#coding":active==16?"#avatar":"");};
        Find<Button>("Author").Click+=delegate{ShowAuthor();};
        Find<Button>("Backup").Click+=delegate{BackupDialog();};
        Find<Button>("Save").Click+=delegate{Save();};
        Find<Button>("Edit").Click+=delegate{Switch(false);};
        Find<Button>("Use").Click+=delegate{Switch(true);};
        Find<Button>("Clear").Click+=delegate{if(!HasDraft()||Confirm("确认清空所有分组尚未保存的输入？已保存的配置不受影响。")){Clear();Draft();}};
        Find<Button>("Launch").Click+=delegate{Launch();};
        w.Closing+=delegate(object o,System.ComponentModel.CancelEventArgs e){
            if(HasDraft()&&!Confirm("关闭后将丢弃尚未保存的输入。已保存的密钥不受影响。\n\n确定关闭？"))e.Cancel=true;
            else Clear();
        };
        Switch(false);
    }
    [STAThread] public static int Main(string[] args){
        bool first;
        using(var gate=new Mutex(true,@"Local\CloudKeyDesk.v1."+System.Security.Principal.WindowsIdentity.GetCurrent().User.Value,out first)){
            try{
                if(!first){MessageBox.Show("已有密钥助手正在运行。请先保留并保存原窗口中需要的输入，关闭原窗口后再打开 2.6.3。");return 1;}
                var app=new Application();
                bool upgraded=false;
                try{upgraded=Vault.AdoptLegacy();}
                catch{MessageBox.Show("未能校验或复制旧密钥库。旧库未被改写，请检查当前账户和目录权限。","密钥库升级失败");return 3;}
                var ui=new Desk();
                if(upgraded)ui.Notice("已读取旧库并保存到固定数据目录，旧版文件仍保留。");
                if(ui.healthy&&(File.Exists(Vault.FileName)||File.Exists(Vault.Runner))){
                    try{Install();}catch{ui.Notice("启动器未更新，请先退出正在运行的 ckrun，核对版本后重新打开。",true);}
                }
                if(args.Length==1&&args[0]=="--media")ui.Filter(3);
                if(args.Length==1&&args[0]=="--token")ui.Filter(5);
                if(args.Length==1&&args[0]=="--cloud")ui.Filter(4);
                app.Run(ui.w);return 0;
            }catch{MessageBox.Show("助手无法启动，请使用 Windows 10/11 与 .NET Framework 4.8，勿在其他窗口输入凭据。");return 2;}
        }
    }
}
