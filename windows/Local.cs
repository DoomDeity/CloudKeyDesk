using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

internal partial class Desk {
    internal sealed class LocalRow {
        internal Site Site;
        internal string Reason,Source;
        internal string[] Values;
        internal bool Ready {get{return Reason=="";}}
        internal bool Separate;
    }
    internal List<LocalRow> LocalRows(Sources sources) {
        var found=new List<LocalRow>();
        var check=Vault.Read();
        var busy=new HashSet<string>(catalog.Where(x=>!x.Alias&&!x.NewToken&&(Stored(x)||Pending(x)))
            .SelectMany(x=>x.EnvNames),StringComparer.OrdinalIgnoreCase);
        foreach(var item in fields.Where(p=>Has(p.Key)))check[item.Key]=item.Value.Password.Trim();
        var existing=new HashSet<string>(check.Where(p=>!p.Key.StartsWith("#")&&p.Key.Split('@')[0]!="QWEATHER_API_HOST"&&!Vault.Identifier(p.Key)).Select(p=>p.Value));
        var reserved=new HashSet<string>(catalog.Select(t=>t.Selector));
        foreach(var item in sources.Items){
            var s=item.Site;var values=item.Values;
            var match=found.FirstOrDefault(r=>r.Site.EnvNames.SequenceEqual(s.EnvNames)&&r.Values.SequenceEqual(values));
            if(match!=null){match.Source+="、"+item.Source;continue;}
            var row=new LocalRow{Site=s,Source=item.Source,Values=values,Reason=""};found.Add(row);
            if(values.Any(string.IsNullOrWhiteSpace)){row.Reason="同组字段不全";continue;}
            if(values.Where((x,i)=>!Vault.Valid(x,s.Vars[i])||s.Mismatch(x)||x.StartsWith("$")||x.StartsWith("%")).Any()||(s.Id=="qweather"&&!Site.ValidHost(values[1]))){
                row.Reason="请核对格式或套餐";continue;
            }
            var sensitive=values.Where((v,i)=>s.Vars[i]!="QWEATHER_API_HOST"&&!Vault.Identifier(s.Vars[i])).ToArray();
            if(sensitive.Distinct().Count()!=sensitive.Length||sensitive.Any(existing.Contains)){
                row.Reason="已有相同值或字段重复";continue;
            }
            if(s.EnvNames.Any(busy.Contains)||(s.Id=="token"&&reserved.Contains(s.Selector))){
                int n=1;
                do{row.Site=s.Named("本机"+(n++));}while(reserved.Contains(row.Site.Selector));
                if(s.Id=="token"){row.Site.Variable=s.Variable;row.Site.DisplayName=s.DisplayName;}
                row.Separate=true;
            }
            reserved.Add(row.Site.Selector);
            foreach(var k in s.EnvNames)busy.Add(k);
            foreach(var v in sensitive)existing.Add(v);
        }
        return found;
    }
    internal int StageLocal(IEnumerable<LocalRow> selection) {
        if(!healthy||manage)return 0;
        var chosen=selection.ToArray();
        if(chosen.Length==0||chosen.Any(x=>!x.Ready))return 0;
        var original=Vault.Read();
        var used=new HashSet<string>(original.Where(p=>!p.Key.StartsWith("#")&&p.Key.Split('@')[0]!="QWEATHER_API_HOST"&&!Vault.Identifier(p.Key)).Select(p=>p.Value));
        foreach(var f in fields.Where(p=>Has(p.Key)&&p.Key.Split('@')[0]!="QWEATHER_API_HOST"&&!Vault.Identifier(p.Key)))used.Add(f.Value.Password.Trim());
        foreach(var row in chosen){
            var s=row.Site;
            for(int i=0;i<s.Vars.Length;i++){
                var k=s.Vars[i];var v=row.Values[i];
                if(original.ContainsKey(k)||(fields.ContainsKey(k)&&Has(k))||!Vault.Valid(v,k)||s.Mismatch(v))return 0;
                if(k.Split('@')[0]!="QWEATHER_API_HOST"&&!Vault.Identifier(k)&&!used.Add(v))return 0;
                original.Add(k,v);
                if(s.Id=="token")original.Add(s.MetaKey,s.DisplayName+"|"+s.Variable);
            }
        }
        Vault.Check(original);
        foreach(var row in chosen){
            var s=row.Site;
            if(s.Profile!=""){Insert(s);if(s.Id=="token")ResetDetails(s);}
            for(int i=0;i<s.Vars.Length;i++)fields[s.Vars[i]].Password=row.Values[i];
        }
        Filter(DraftsTab);
        return chosen.Length;
    }
    internal Window LocalPicker(List<LocalRow> candidates,List<LocalRow> selected,int skipped=0){
        var dlg=new Window{Title="从本机收录 · 仅预览来源和状态",WindowStartupLocation=WindowStartupLocation.CenterOwner,
            Width=Math.Min(710,SystemParameters.WorkArea.Width-30),Height=Math.Min(650,SystemParameters.WorkArea.Height-35),
            MinWidth=480,MinHeight=340,FontFamily=w.FontFamily,Background=Color("#F4F7FB"),Foreground=Color("#183553")};
        var body=new DockPanel{Margin=new Thickness(20),Background=Color("#F4F7FB")};dlg.Content=body;
        var top=new StackPanel();DockPanel.SetDock(top,Dock.Top);body.Children.Add(top);
        var rowsReady=candidates.Where(c=>c.Ready).ToArray();
        top.Children.Add(Text("可选 "+rowsReady.Length+" 组  ·  已跳过 "+(candidates.Count-rowsReady.Length)+" 组",19,"#133453",true));
        var tip=Text("只读 Windows 变量和指定应用配置。同值合并，不同值另存为「本机」组。请核对平台与套餐，勾选后回主界面保存，来源不会被改写。",13,"#405A77");
        tip.TextWrapping=TextWrapping.Wrap;tip.Margin=new Thickness(0,7,0,12);top.Children.Add(tip);
        if(skipped>0)top.Children.Add(Text("有 "+skipped+" 个来源读取异常，已跳过。",13,"#8D4718"));
        var footer=new DockPanel{Margin=new Thickness(0,14,0,0)};DockPanel.SetDock(footer,Dock.Bottom);body.Children.Add(footer);
        var add=Small("加入本次填写", "#FFFFFF","#125EB5");add.IsEnabled=false;add.Padding=new Thickness(16,9,16,9);
        DockPanel.SetDock(add,Dock.Right);footer.Children.Add(add);
        var cancel=new Button{Content="取消",IsCancel=true,Padding=new Thickness(12,6,12,6),Margin=new Thickness(0,0,10,0)};
        DockPanel.SetDock(cancel,Dock.Right);footer.Children.Add(cancel);
        var pickAll=new CheckBox{Content="全选可用项",VerticalAlignment=VerticalAlignment.Center,IsEnabled=rowsReady.Length>0};footer.Children.Add(pickAll);
        var list=new StackPanel();
        body.Children.Add(new ScrollViewer{Content=list,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled});
        var choices=new Dictionary<CheckBox,LocalRow>();bool syncing=false;
        foreach(var result in candidates.OrderByDescending(x=>x.Ready).ThenBy(x=>x.Site.Group)){
            var s=result.Site;
            var lines=new StackPanel();
            var title=Text(s.Title+(result.Ready?(result.Separate?"  ·  另存为 "+s.Profile:s.Id=="token"?"  ·  自定义组":"  ·  默认组"):"  ·  "+result.Reason),14,"#183552",true);title.TextWrapping=TextWrapping.Wrap;lines.Children.Add(title);
            var names=Text(result.Source+"   /   "+String.Join(" + ",s.EnvNames),12,"#425975");
            names.TextWrapping=TextWrapping.Wrap;lines.Children.Add(names);
            var box=new CheckBox{Content=lines,IsEnabled=result.Ready,Padding=new Thickness(8,0,0,0),VerticalContentAlignment=VerticalAlignment.Center};
            System.Windows.Automation.AutomationProperties.SetName(box,s.Title);
            list.Children.Add(new Border{Background=Brushes.White,Child=box,Margin=new Thickness(0,0,5,4),Padding=new Thickness(12,8,12,8),CornerRadius=new CornerRadius(5)});
            if(!result.Ready)continue;
            choices.Add(box,result);
            box.Click+=delegate{
                syncing=true;
                pickAll.IsChecked=choices.Keys.All(x=>x.IsChecked==true);
                syncing=false;
                add.IsEnabled=choices.Keys.Any(x=>x.IsChecked==true);
            };
        }
        if(candidates.Count==0)list.Children.Add(Text("未检测到可识别的配置。可取消并返回手动填写。",14,"#39506E"));
        pickAll.Click+=delegate{if(!syncing){foreach(var box in choices.Keys)box.IsChecked=pickAll.IsChecked;add.IsEnabled=pickAll.IsChecked==true;}};
        add.Click+=delegate{selected.AddRange(choices.Where(p=>p.Key.IsChecked==true).Select(p=>p.Value));dlg.DialogResult=true;};
        return dlg;
    }
    void PickLocal(){
        if(!healthy||manage)return;
        try {
            var src=Sources.Scan();
            var chosen=new List<LocalRow>();
            var dlg=LocalPicker(LocalRows(src),chosen,src.Skipped);dlg.Owner=w;
            if(dlg.ShowDialog()!=true)return;
            int count=StageLocal(chosen);
            if(count==0)Notice("选中配置重复、不完整或有变动。请分组核对后重试，未自动保存。",true);
            else Notice("已加入 "+count+" 组。请核对本次全部填写，点击「一键加密保存」后生效。");
        }catch{Notice("收录未完成。请核对当前账户及已有配置，未自动保存。",true);}
    }
}