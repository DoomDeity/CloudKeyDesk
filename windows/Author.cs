using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Markup;
using System.Windows.Automation;
using Microsoft.Win32;

internal partial class Desk {
    static Stream WeChatImage(){
        var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("WeChat.jpg");
        if(stream==null)throw new InvalidDataException();
        return stream;
    }
    void ShowAuthor(){
        try{
            var dlg=AuthorDialog(url=>Process.Start(new ProcessStartInfo(url){UseShellExecute=true}));
            dlg.Owner=w;
            dlg.ShowDialog();
        }catch{Notice("无法打开作者信息，请检查程序文件是否完整。",true);}
    }
    internal Window AuthorDialog(Action<string> open){
        Window dlg;
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Author.xaml"))
            dlg=(Window)XamlReader.Load(stream);
        dlg.Width=Math.Min(700,SystemParameters.WorkArea.Width-20);
        dlg.MaxHeight=SystemParameters.WorkArea.Height-18;
        var left=(StackPanel)dlg.FindName("Sites");
        Action<string,string> addSite=(title,host)=>{
            var url="https://"+host+"/";
            var content=new DockPanel();
            var arrow=Text("访问  ↗",13,"#095898",true);
            arrow.Margin=new Thickness(8,0,0,0);DockPanel.SetDock(arrow,Dock.Right);content.Children.Add(arrow);
            var lines=new StackPanel();lines.Children.Add(Text(title,15,"#18395C",true));
            var href=Text(host,13,"#165DA4");href.Margin=new Thickness(0,3,0,0);lines.Children.Add(href);
            content.Children.Add(lines);
            var button=new Button{Content=content,Padding=new Thickness(15,11,15,11),
                ToolTip=url,Tag=url,Margin=new Thickness(0,10,0,0)};
            AutomationProperties.SetName(button,"访问 "+title+" "+host);
            button.Click+=delegate{
                try{open(url);}
                catch{MessageBox.Show(dlg,"无法打开默认浏览器，请手动访问 "+url,"打开网站");}
            };
            left.Children.Add(button);
        };
        addSite("飞云零狼导航","nav.lumos.asia");
        addSite("Lumos AI","lumos.asia");
        addSite("FlyWolf World","flywolf.top");
        var bitmap=new BitmapImage();
        using(var stream=WeChatImage()){
            bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;
            bitmap.StreamSource=stream;bitmap.EndInit();bitmap.Freeze();
        }
        ((Image)dlg.FindName("WeChat")).Source=bitmap;
        var download=(Button)dlg.FindName("SaveQr");
        download.Click+=delegate{
            var picker=new SaveFileDialog{Filter="JPEG 图片 (*.jpg)|*.jpg",FileName="飞云零狼-微信二维码.jpg",DefaultExt=".jpg",Title="保存作者微信二维码",OverwritePrompt=true};
            try{
                if(picker.ShowDialog(dlg)!=true)return;
                using(var input=WeChatImage())using(var output=new FileStream(picker.FileName,FileMode.Create,FileAccess.Write))input.CopyTo(output);
                download.Content="已保存 · 再次保存";
            }catch{MessageBox.Show(dlg,"图片未能保存，请换一个新文件名或其他位置。","保存二维码");}
        };
        return dlg;
    }
}
