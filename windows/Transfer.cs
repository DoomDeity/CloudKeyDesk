using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using Path=System.IO.Path;
using Keys=System.Collections.Generic.Dictionary<string,string>;

internal static class Portable {
    // CKD-BK01 || salt(16) || IV(16) || ciphertext || HMAC-SHA256(32)
    const int Header=40, Max=8*1024*1024;
    static readonly byte[] Magic=Encoding.ASCII.GetBytes("CKD-BK01");
    [DllImport("bcrypt.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern int BCryptOpenAlgorithmProvider(out IntPtr alg,string algorithm,string provider,uint flags);
    [DllImport("bcrypt.dll",ExactSpelling=true)]
    static extern int BCryptDeriveKeyPBKDF2(IntPtr alg,byte[] pwd,int n,byte[] salt,int saltSize,ulong iterations,[Out] byte[] dest,int size,uint flags);
    [DllImport("bcrypt.dll",ExactSpelling=true)]
    static extern int BCryptCloseAlgorithmProvider(IntPtr alg,uint flags);
    internal static void Wipe(params byte[][] blocks){foreach(var b in blocks)if(b!=null)Array.Clear(b,0,b.Length);}
    static byte[] Slice(byte[] b,int start,int len){
        var result=new byte[len];Buffer.BlockCopy(b,start,result,0,len);return result;
    }
    static void Derive(byte[] pwd,byte[] salt,byte[] aes,byte[] mac){
        IntPtr alg;var both=new byte[64];
        if(BCryptOpenAlgorithmProvider(out alg,"SHA256",null,8)!=0)throw new CryptographicException();
        try{
            if(BCryptDeriveKeyPBKDF2(alg,pwd,pwd.Length,salt,16,600000UL,both,64,0)!=0)throw new CryptographicException();
            Buffer.BlockCopy(both,0,aes,0,32);Buffer.BlockCopy(both,32,mac,0,32);
        }finally{Wipe(both);BCryptCloseAlgorithmProvider(alg,0);}
    }
    internal static bool Equal(byte[] left,byte[] right){
        if(left.Length!=right.Length)return false;
        int diff=0;for(int i=0;i<left.Length;i++)diff|=left[i]^right[i];return diff==0;
    }
    static byte[] Crypt(bool enc,byte[] data,int start,int len,byte[] key,byte[] iv){
        using(var alg=new AesCryptoServiceProvider()){
            alg.Mode=CipherMode.CBC;alg.Padding=PaddingMode.PKCS7;
            using(var op=enc?alg.CreateEncryptor(key,iv):alg.CreateDecryptor(key,iv))
                return op.TransformFinalBlock(data,start,len);
        }
    }
    internal static byte[] Seal(Keys values,byte[] pwd){
        if(values.Count==0||pwd.Length<12)throw new InvalidDataException();
        var salt=new byte[16];var iv=new byte[16];var aes=new byte[32];var mac=new byte[32];
        using(var rng=RandomNumberGenerator.Create()){rng.GetBytes(salt);rng.GetBytes(iv);}
        var plain=Vault.Encode(values);
        try{
            Derive(pwd,salt,aes,mac);
            var cipher=Crypt(true,plain,0,plain.Length,aes,iv);
            var file=new byte[Header+cipher.Length+32];
            Magic.CopyTo(file,0);salt.CopyTo(file,8);iv.CopyTo(file,24);cipher.CopyTo(file,Header);
            using(var h=new HMACSHA256(mac))h.ComputeHash(file,0,file.Length-32).CopyTo(file,file.Length-32);
            return file;
        }finally{Wipe(plain,aes,mac);}
    }
    internal static Keys Open(byte[] file,byte[] pwd){
        int len=file.Length-Header-32;
        if(file.Length>Max||len<16||len%16!=0||!Equal(Magic,Slice(file,0,8)))throw new InvalidDataException();
        var aes=new byte[32];var mac=new byte[32];byte[] plain=null;
        try{
            Derive(pwd,Slice(file,8,16),aes,mac);
            using(var h=new HMACSHA256(mac)){
                if(!Equal(h.ComputeHash(file,0,file.Length-32),Slice(file,file.Length-32,32)))throw new CryptographicException();
            }
            plain=Crypt(false,file,Header,len,aes,Slice(file,24,16));
            var result=Vault.Decode(plain);
            if(result.Count==0)throw new InvalidDataException();
            return result;
        }finally{Wipe(plain,aes,mac);}
    }
    internal static Keys Load(string path,byte[] pwd){
        using(var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))
        using(var r=new BinaryReader(f)){
            if(f.Length>Max)throw new InvalidDataException();
            return Open(r.ReadBytes((int)f.Length),pwd);
        }
    }
    internal static void Export(string path,Keys values,byte[] pwd){
        if(!path.EndsWith(".ckbackup",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
        var packet=Seal(values,pwd);
        var temp=Path.Combine(Path.GetDirectoryName(path),Guid.NewGuid().ToString("N")+".tmp");
        try{
            using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                output.Write(packet,0,packet.Length);output.Flush(true);
            }
            var check=Load(temp,pwd);
            if(check.Count!=values.Count||values.Any(p=>check[p.Key]!=p.Value))throw new InvalidDataException();
            check.Clear();File.Move(temp,path);
        }finally{if(File.Exists(temp))File.Delete(temp);}
    }
    internal static Site[] Groups(Keys values){return Site.Stored(values.Keys).Select(s=>s.Bound(values)).ToArray();}
    internal static Keys SelectValues(Keys values,IEnumerable<Site> list){
        var names=new HashSet<string>(list.SelectMany(s=>s.Vars.Concat(new[]{s.MetaKey})));
        var result=values.Where(p=>names.Contains(p.Key)).ToDictionary(p=>p.Key,p=>p.Value);
        Vault.Check(result);return result;
    }
    internal static Keys Merge(Keys original,Keys incoming,bool overwrite,List<string> added,List<string> changed,List<string> skipped){
        Vault.Check(original);Vault.Check(incoming);
        var result=new Keys(original);
        foreach(var site in Groups(incoming)){
            if(!original.ContainsKey(site.Vars[0]))added.Add(site.Caption);
            else if(!overwrite||(site.Vars.All(k=>original[k]==incoming[k])&&original.FirstOrDefault(p=>p.Key==site.MetaKey).Value==incoming.FirstOrDefault(p=>p.Key==site.MetaKey).Value)){skipped.Add(site.Caption);continue;}
            else changed.Add(site.Caption);
            foreach(var k in site.Vars)result[k]=incoming[k];
            if(incoming.ContainsKey(site.MetaKey))result[site.MetaKey]=incoming[site.MetaKey];
            else result.Remove(site.MetaKey);
        }
        Vault.Check(result);return result;
    }
}

internal partial class Desk {
    static byte[] PasswordBytes(PasswordBox box,bool creating){
        using(var sec=box.SecurePassword){
            if(sec.Length<12||sec.Length>256)throw new ArgumentException();
            var chars=new char[sec.Length];
            var mem=Marshal.SecureStringToGlobalAllocUnicode(sec);
            try{
                Marshal.Copy(mem,chars,0,chars.Length);
                if(creating&&(chars.Distinct().Count()<5||Char.IsWhiteSpace(chars[0])||Char.IsWhiteSpace(chars[chars.Length-1])))throw new ArgumentException();
                return new UTF8Encoding(false,true).GetBytes(chars);
            }finally{Array.Clear(chars,0,chars.Length);Marshal.ZeroFreeGlobalAllocUnicode(mem);}
        }
    }
    static TextBlock Line(string s,int size=13,string color="#37556E",bool bold=false){
        var b=Text(s,size,color,bold);b.TextWrapping=TextWrapping.Wrap;b.TextTrimming=TextTrimming.None;
        b.Margin=new Thickness(0,5,0,6);return b;
    }
    internal Window TransferWindow(bool restore,bool lockSelection=false) {
        var selected=catalog.Where(s=>picks[s].IsChecked==true).ToArray();
        int n=Site.Stored(saved).Length;
        var pane=new StackPanel{Margin=new Thickness(22,12,22,18)};
        var dlg=new Window{
            Title="本机 API 密钥助手 2.6.2 · 备份与恢复",Background=Color("#F4F7FB"),Foreground=Color("#17324C"),
            FontFamily=w.FontFamily,FontSize=14,Width=575,SizeToContent=SizeToContent.Height,
            MaxHeight=SystemParameters.WorkArea.Height-30,ResizeMode=ResizeMode.NoResize,WindowStartupLocation=WindowStartupLocation.CenterOwner,
            Content=new ScrollViewer{Content=pane,Background=Color("#F4F7FB"),VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled},
            ShowInTaskbar=false
        };
        dlg.Resources=w.Resources;
        pane.Children.Add(Line("备份与恢复",21,"#102A47",true));
        pane.Children.Add(Line("本机  ·  "+Environment.MachineName+"   /   "+Environment.UserName+"     已保存 "+n+" 组",13));
        var row=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,6,0,7)};
        var outTab=new Button{Content="加密导出",Margin=new Thickness(0,0,8,0)};
        var inTab=new Button{Content="从备份导入"};
        row.Children.Add(outTab);row.Children.Add(inTab);pane.Children.Add(row);
        var intro=Line("");pane.Children.Add(intro);
        var selectedOnly=new CheckBox{Content="只导出「密钥管理」中已勾选的项目（"+selected.Length+" 项）",IsChecked=selected.Length>0,IsEnabled=selected.Length>0&&!lockSelection,Margin=new Thickness(0,6,0,5)};
        var overwrite=new CheckBox{Content="允许替换同名配置（写入前将列出变更并再次确认）",Margin=new Thickness(0,6,0,5)};
        pane.Children.Add(selectedOnly);pane.Children.Add(overwrite);
        var pwLabel=Line("",14,"#152E48",true);var pw2Label=Line("再次输入相同的备份密码",14,"#152E48",true);
        var pw=new PasswordBox{ContextMenu=null,PasswordChar='●'};
        var again=new PasswordBox{ContextMenu=null,PasswordChar='●'};
        pane.Children.Add(pwLabel);pane.Children.Add(pw);pane.Children.Add(pw2Label);pane.Children.Add(again);
        var warning=Line("",13,"#905011");pane.Children.Add(warning);
        var statusLine=Line("",13,"#AC372A",true);pane.Children.Add(statusLine);
        var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
        var close=new Button{Content="取消",IsCancel=true,Margin=new Thickness(0,0,10,0)};
        var action=new Button{Background=Color("#0963CC"),Foreground=Brushes.White};
        buttons.Children.Add(close);buttons.Children.Add(action);pane.Children.Add(buttons);
        Action<bool> update=delegate(bool importing){
            restore=importing;
            pw.Clear();again.Clear();overwrite.IsChecked=false;
            statusLine.Text="";outTab.Background=Color(!restore?"#143E63":"#E6ECF4");inTab.Background=Color(restore?"#143E63":"#E6ECF4");
            outTab.Foreground=restore?Color("#294767"):Brushes.White;inTab.Foreground=!restore?Color("#294767"):Brushes.White;
            selectedOnly.Visibility=pw2Label.Visibility=again.Visibility=restore?Visibility.Collapsed:Visibility.Visible;
            overwrite.Visibility=restore?Visibility.Visible:Visibility.Collapsed;
            pwLabel.Text=restore?"请输入导出时设置的备份密码（隐藏输入）":"设置独立备份密码（隐藏输入，12–256 个字符）";
            action.Content=restore?"选择备份并预览…":"选择位置并加密导出…";action.IsEnabled=restore||n>0;
            intro.Text=restore?"选择自己创建的 .ckbackup 文件，先核对平台清单。默认只补充缺少的配置，确认后用本机当前账户重新加密。":
                n==0?"本机尚无已保存配置。请先保存密钥，或切换到「从备份导入」。":"默认导出所有已保存的密钥。若只想带走部分，请先在「密钥管理」中勾选。导出前会列出范围。";
            if(!restore&&lockSelection)intro.Text="将加密导出勾选的 "+selected.Length+" 组，请核对导出范围。";else if(!restore&&selected.Length>0)intro.Text="已检测到勾选项，默认仅导出所选组。取消下方勾选可导出本机全部已保存的密钥。";
            warning.Text=(restore?"不要输入 Windows 密码、云账号密码或 API Key。密码错误或文件损坏时不会写入。":"至少包含 5 种不同字符，首尾不留空格。请勿使用登录密码或 API Key。忘记密码无法恢复，请将密码与文件分开保管。")+
                " 点击下方按钮继续，通常需 1–5 秒。提示异常可按 Esc 取消。";
        };
        outTab.Click+=delegate{update(false);};inTab.Click+=delegate{update(true);};
        update(restore);
        dlg.Closed+=delegate{pw.Clear();again.Clear();};
        action.Click+=delegate{
            byte[] pass=null,second=null;bool written=false;
            const string ext="密钥助手加密备份 (*.ckbackup)|*.ckbackup";
            statusLine.Text="";
            try{
                try{
                    pass=PasswordBytes(pw,!restore);
                    if(!restore){
                        second=PasswordBytes(again,true);
                        if(!Portable.Equal(pass,second)){statusLine.Text="两次密码不一致，请重新输入。";return;}
                    }
                }catch(ArgumentException){statusLine.Text=restore?"请填写导出时的完整密码，长度为 12–256 个字符。":"请按上方长度和字符要求输入两次相同的独立密码。";return;}
                var current=Vault.Read();
                if(!restore){
                    var values=selectedOnly.IsChecked==true?Portable.SelectValues(current,selected):current;
                    var groups=Portable.Groups(values);
                    if(groups.Length==0){statusLine.Text="没有可导出的已保存配置。";return;}
                    foreach(var v in current.Values){
                        var temp=Encoding.UTF8.GetBytes(v);
                        try{if(Portable.Equal(temp,pass)){statusLine.Text="请另外设置独立密码，勿使用密钥作为密码。";return;}}
                        finally{Portable.Wipe(temp);}
                    }
                    var save=new SaveFileDialog{Filter=ext,DefaultExt=".ckbackup",AddExtension=true,OverwritePrompt=false,
                        Title="选择自己的本机目录或移动盘，请使用新文件名",FileName="API密钥备份-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".ckbackup"};
                    if(save.ShowDialog(dlg)!=true)return;
                    if(File.Exists(save.FileName)||!save.FileName.EndsWith(".ckbackup",StringComparison.OrdinalIgnoreCase)){
                        statusLine.Text="请使用新的 .ckbackup 文件名，已有文件不会被覆盖。";return;
                    }
                    if(MessageBox.Show(dlg,"确认加密导出 "+groups.Length+" 组凭据？\n\n"+String.Join("、",groups.Select(g=>g.Caption))+
                        "\n\n保存位置\n"+save.FileName+"\n\n请避开共享目录和不受信任的同步盘。","核对导出范围",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
                    Portable.Export(save.FileName,values,pass);
                    MessageBox.Show(dlg,"已加密导出并回读校验 "+groups.Length+" 组。\n\n"+save.FileName+"\n\n换电脑后，在助手中选择「备份与恢复 → 从备份导入」。","导出成功");
                    Notice("已加密导出 "+groups.Length+" 组，原配置保持不变。");
                }else{
                    var open=new OpenFileDialog{Filter=ext,Title="选择自己创建的密钥备份文件",CheckFileExists=true};
                    if(open.ShowDialog(dlg)!=true)return;
                    Keys incoming;
                    try{incoming=Portable.Load(open.FileName,pass);}
                    catch(CryptographicException){statusLine.Text="密码不正确或备份已损坏，未写入任何配置。";return;}
                    catch(InvalidDataException){statusLine.Text="无效或不兼容的备份文件，未写入任何配置。";return;}
                    var added=new List<string>();var changed=new List<string>();var skipped=new List<string>();
                    var merged=Portable.Merge(current,incoming,overwrite.IsChecked==true,added,changed,skipped);
                    if(added.Count+changed.Count==0){statusLine.Text="没有新增或需替换的配置，已保留本机 "+skipped.Count+" 组同名项。";return;}
                    string preview="导入到 "+Environment.MachineName+" / "+Environment.UserName;
                    if(added.Count>0)preview+="\n\n新增 "+added.Count+" 组\n"+String.Join("、",added);
                    if(changed.Count>0)preview+="\n\n将替换 "+changed.Count+" 组，原值无法从本机找回\n"+String.Join("、",changed);
                    if(skipped.Count>0)preview+="\n\n跳过 "+skipped.Count+" 组同名项\n"+String.Join("、",skipped);
                    if(MessageBox.Show(dlg,preview+"\n\n确认导入？","核对导入范围",MessageBoxButton.YesNo,MessageBoxImage.Warning,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
                    var now=Vault.Read();
                    if(now.Count!=current.Count||current.Any(p=>!now.ContainsKey(p.Key)||now[p.Key]!=p.Value))throw new IOException();
                    Vault.Write(merged);written=true;var verify=Vault.Read();
                    if(verify.Count!=merged.Count||merged.Any(p=>verify[p.Key]!=p.Value))throw new IOException();
                    Refresh();if(manage)Filter(All);else Filter(SavedTab);EnsureRunner();
                    Notice("导入并回读成功，新增 "+added.Count+" 组，替换 "+changed.Count+" 组，跳过 "+skipped.Count+" 组。");
                }
                dlg.Close();
            }catch(InvalidDataException){statusLine.Text="凭据冲突或格式无效，请检查导入范围。";}
            catch(Exception){statusLine.Text=written?"已写入，回读异常。请关闭重开核对。":"操作未完成，请核对文件、磁盘权限及启动器状态。";}
            finally{Portable.Wipe(pass,second);pw.Clear();again.Clear();}
        };
        return dlg;
    }
    void BackupDialog(bool lockSelection=false){
        if(!healthy){Notice("请先检查本机配置和登录账户，未进行导入或导出。",true);return;}
        if(HasDraft()){Notice("有尚未保存的输入，请先保存或清空再进行备份与恢复。",true);return;}
        try{var dlg=TransferWindow(saved.Count==0,lockSelection);dlg.Owner=w;dlg.ShowDialog();}
        catch{Notice("未能打开备份窗口。请重开助手核对状态。",true);}
    }
}
