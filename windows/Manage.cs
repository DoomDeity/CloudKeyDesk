using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using Microsoft.Win32;

internal partial class Desk {
    bool batching;
    Site[] Selected(){return catalog.Where(s=>Stored(s)&&picks.ContainsKey(s)&&picks[s].IsChecked==true).ToArray();}
    Site[] VisibleRows(){return catalog.Where(s=>Stored(s)&&InTab(s,active)).ToArray();}
    void SelectRows(Site[] items,bool on){
        batching=true;
        try{foreach(var s in items)picks[s].IsChecked=on;}
        finally{batching=false;}
        SelectionChanged();
    }
    void ToggleScope(){
        var scope=VisibleRows();
        SelectRows(scope,!scope.All(s=>picks[s].IsChecked==true));
    }
    void SelectionChanged(){
        if(!manage||batching)return;
        var scope=VisibleRows();var selected=Selected();
        int count=selected.Length,inScope=scope.Count(s=>picks[s].IsChecked==true),hidden=count-inScope;
        bool all=scope.Length>0&&inScope==scope.Length;
        var toggle=Find<Button>("SelectScope");
        toggle.Content=all?"取消全选":"全选";
        toggle.ToolTip=(all?"取消勾选当前列表的 ":"勾选当前列表的 ")+scope.Length+" 组";
        toggle.IsEnabled=healthy&&scope.Length>0;
        Find<Button>("Deselect").Visibility=hidden>0||count>0&&!all?Visibility.Visible:Visibility.Collapsed;
        Find<TextBlock>("SelectedCount").Text="已选 "+count+" 组"+(hidden>0?"，其他分类 "+hidden+" 组":"");
        var export=Find<Button>("ExportSelected");var delete=Find<Button>("DeleteSelected");var use=Find<Button>("Launch");
        bool pending=HasDraft();
        bool enabled=healthy&&count>0&&!pending;
        bool clash=Site.Conflict(selected);
        export.IsEnabled=delete.IsEnabled=enabled;
        use.IsEnabled=enabled&&!clash;
        export.Content=count==0?"加密导出所选":"加密导出 "+count+" 组";
        delete.Content=count==0?"删除所选":"删除 "+count+" 组";
        use.Content=count==0?"临时提供给程序…":"提供给程序（"+count+" 组）…";
        use.ToolTip="高级用法。仅供明确支持环境变量的本机程序。";
        if(!healthy){Notice("读取失败，已停用管理操作。",true);return;}
        Notice(pending?"请先保存或清空未保存的输入。":count==0?"请勾选需要管理的密钥。":clash?"所选组包含同名变量，可导出或删除，不能同时用于一个程序。":"已选择 "+count+" 组，可加密导出或删除。",clash||pending);
        Find<TextBlock>("Sub").Text=hidden>0?"批量操作包含其他分类的选择。点击「清空选择」可全部取消。":"保存和备份不需要启动其他程序。";
    }
    Window ActionDialog(string title,out DockPanel body){
        body=new DockPanel{Margin=new Thickness(21,16,21,16),Background=Color("#F4F7FB")};
        return new Window{Title=title,Background=Color("#F4F7FB"),Resources=w.Resources,FontFamily=w.FontFamily,
            WindowStartupLocation=WindowStartupLocation.CenterOwner,ShowInTaskbar=false,Content=body,
            Width=Math.Min(640,SystemParameters.WorkArea.Width-24),Height=Math.Min(460,SystemParameters.WorkArea.Height-36),MinWidth=470,MinHeight=345};
    }
    StackPanel Section(DockPanel root,Dock side){
        var pane=new StackPanel();DockPanel.SetDock(pane,side);root.Children.Add(pane);return pane;
    }
    void ListSelection(DockPanel body,Site[] sites,bool variables){
        var list=new StackPanel();
        foreach(var site in sites){
            var item=Line(site.Caption+(variables?"\n原始变量   "+String.Join("   ",site.EnvNames)+(site.OpenAI?"   "+site.BaseVar:""):""),13,"#243E5C");
            list.Children.Add(new Border{Child=item,Padding=new Thickness(10,3,10,3),Background=Color("#FFFFFF"),Margin=new Thickness(0,0,4,4),CornerRadius=new CornerRadius(5)});
        }
        body.Children.Add(new ScrollViewer{Content=list,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled});
    }
    Window DeleteDialog(Site[] sites){
        DockPanel body;var dlg=ActionDialog("确认删除保存的密钥",out body);
        var top=Section(body,Dock.Top);
        top.Children.Add(Line("从助手删除以下 "+sites.Length+" 组密钥？",19,"#832E21",true));
        top.Children.Add(Line("删除后无法在助手中撤销。原环境变量、应用配置、云端密钥及已有备份保持不变。请核对下面的全部组名。",13));
        var affected=Site.List.Where(x=>x.Alias&&sites.Any(s=>s.Id==x.Source)).Select(x=>x.Title).ToArray();
        if(affected.Length>0)top.Children.Add(Line("以下入口也将无法再使用所删组："+String.Join("、",affected),13,"#9A4520"));
        var bottom=Section(body,Dock.Bottom);
        var ack=new CheckBox{Content="我已核对以上组名，确认从助手删除",Margin=new Thickness(0,12,0,0),FontSize=14};
        bottom.Children.Add(ack);
        var actions=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,12,0,0)};
        var cancel=new Button{Content="取消",IsCancel=true,IsDefault=true};
        var remove=new Button{Content="确认删除 "+sites.Length+" 组",Background=Color("#A93126"),Foreground=Color("#FFFFFF"),IsEnabled=false,Margin=new Thickness(10,0,0,0)};
        ack.Checked+=delegate{remove.IsEnabled=true;};ack.Unchecked+=delegate{remove.IsEnabled=false;};
        remove.Click+=delegate{if(ack.IsChecked==true)dlg.DialogResult=true;};
        actions.Children.Add(cancel);actions.Children.Add(remove);bottom.Children.Add(actions);
        ListSelection(body,sites,false);return dlg;
    }
    void DeleteWithConfirmation(Site[] sites){
        if(!healthy||sites.Length==0||!sites.All(Stored))return;
        if(HasDraft()){Notice("请先保存或清空草稿，再删除密钥。",true);return;}
        try{
            var snapshot=Vault.Read();
            if(!saved.SetEquals(snapshot.Keys))throw new IOException();
            var dlg=DeleteDialog(sites);dlg.Owner=w;
            if(dlg.ShowDialog()!=true)return;
            CommitRemoval(sites,snapshot);
        }catch{Notice("无法确认删除结果，请重新打开核对。",true);}
    }
    void CommitRemoval(Site[] sites,Dictionary<string,string> before){
        var data=Vault.Read();
        if(!healthy||HasDraft()||!sites.All(Stored)||data.Count!=before.Count||before.Any(p=>!data.ContainsKey(p.Key)||data[p.Key]!=p.Value))throw new IOException();
        foreach(var s in sites){
            foreach(var k in s.Vars)if(!data.Remove(k))throw new IOException();
            data.Remove(s.MetaKey);
        }
        Vault.Check(data);Vault.Write(data);
        var verify=Vault.Read();
        if(verify.Count!=data.Count||data.Any(p=>!verify.ContainsKey(p.Key)||verify[p.Key]!=p.Value))throw new IOException();
        SelectRows(sites,false);
        foreach(var s in sites)DropRow(s);
        Refresh();
        if(healthy)Notice("已从助手删除 "+sites.Length+" 组，剩余 "+Site.Stored(verify.Keys).Length+" 组。");
    }
    Window ProgramDialog(Site[] sites,Action<string,string> done){
        DockPanel body;var dlg=ActionDialog("临时提供给程序",out body);
        dlg.Height=Math.Min(480,SystemParameters.WorkArea.Height-36);
        var top=Section(body,Dock.Top);
        top.Children.Add(Line("让一个程序临时使用 "+sites.Length+" 组密钥",18,"#152F4A",true));
        top.Children.Add(Line("仅在程序明确支持环境变量时使用。例如自写工具的说明要求读取 DEEPSEEK_API_KEY，就选择该工具的 .exe。普通保存、备份无需这一步。不确定时请取消。",13));
        var options=new List<string>{"原始变量"};
        if(sites.Length==1&&sites[0].OpenAI)options.Add("OpenAI 兼容");
        if(sites.Length==1&&sites[0].Anth!="")options.Add("Anthropic 兼容");
        var modes=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,6,0,0)};
        top.Children.Add(modes);
        var hint=Line("",13,"#125F8D");top.Children.Add(hint);
        string protocol="native";string target="";
        foreach(var choice in options){
            string name=choice;
            var radio=new RadioButton{Content=name,Margin=new Thickness(0,0,15,0),GroupName="protocol"};
            radio.Checked+=delegate{
                protocol=name=="原始变量"?"native":name=="OpenAI 兼容"?"openai":"anthropic";
                hint.Text=protocol=="native"?"使用下方原有变量名。程序及其子进程可以读取这些密钥，请只选需要的组。":
                    protocol=="openai"?"传入 OPENAI_API_KEY 和 OPENAI_BASE_URL，地址为 "+sites[0].Endpoint:
                    "传入 "+(sites[0].Id=="claude"?"ANTHROPIC_API_KEY":"ANTHROPIC_AUTH_TOKEN")+" 和 ANTHROPIC_BASE_URL，地址为 "+sites[0].Anth;
            };
            modes.Children.Add(radio);if(name=="原始变量")radio.IsChecked=true;
        }
        var bottom=Section(body,Dock.Bottom);
        var path=Line("尚未指定程序。请先退出目标程序的已有实例。",13);path.MaxHeight=60;path.TextTrimming=TextTrimming.CharacterEllipsis;
        bottom.Children.Add(path);
        var actions=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,8,0,0)};
        bottom.Children.Add(actions);
        var cancel=new Button{Content="取消",IsCancel=true};
        var browse=new Button{Content="选择程序文件…",Margin=new Thickness(8,0,8,0)};
        var run=new Button{Content="确认并启动",IsEnabled=false,Background=Color("#115FBC"),Foreground=Color("#FFFFFF")};
        browse.Click+=delegate{
            var dialog=new OpenFileDialog{Filter="Windows 应用程序 (*.exe)|*.exe",Title="选择明确支持上述变量的程序",CheckFileExists=true};
            if(dialog.ShowDialog(dlg)!=true)return;
            target=dialog.FileName;path.Text=target;path.ToolTip=target;run.IsEnabled=true;
        };
        run.Click+=delegate{if(target!=""){done(target,protocol);dlg.DialogResult=true;}};
        actions.Children.Add(cancel);actions.Children.Add(browse);actions.Children.Add(run);
        ListSelection(body,sites,true);return dlg;
    }
    void Launch(){
        var sites=Selected().Select(s=>s.Id=="ark"&&coding[s].IsChecked==true?Site.Resolve("ark-code"+(s.Profile==""?"":"@"+s.Profile)):s).ToArray();
        if(sites.Length==0||!healthy||HasDraft()||Site.Conflict(sites))return;
        string file="",mode="";
        var dlg=ProgramDialog(sites,(path,protocol)=>{file=path;mode=protocol;});dlg.Owner=w;
        if(dlg.ShowDialog()!=true)return;
        try{
            using(var child=Vault.Start(sites,file,new string[0],Vault.Read(),mode)){}
            SelectRows(Selected(),false);Notice("已启动程序，本次选择已清空。");
        }catch{Notice("启动失败，请核对程序路径和密钥配置。",true);}
    }
}