from pathlib import Path
import sys,shutil
src,qa=map(Path,sys.argv[1:])
q=qa/'app'
shutil.copytree(src,q)
s=(q/'main.js').read_text('utf-8')
s=s.replace('webPreferences:{preload:', 'webPreferences:{backgroundThrottling:false,preload:')
s=s.replace("const home=app.getPath('home'),root=path.join(app.getPath('appData'),'CloudKeyDesk')","const home=process.env.TEST_ROOT,root=path.join(home,'test-profile')")
s=s.replace("scan(home,process.env,db)","scan(home,{FIRECRAWL_API_KEY:'Demo_Fire_2026'},db)")
s=s.replace("win.once('ready-to-show',()=>win.show())","win.webContents.on('render-process-gone',()=>app.exit(2))")
s=s.replace(' await show()',""" dialog.showSaveDialog=async()=>({canceled:false,filePath:path.join(home,'demo.ckbackup')})
 dialog.showOpenDialog=async()=>({canceled:false,filePaths:[path.join(home,'demo.ckbackup')]})
 dialog.showMessageBox=async()=>({response:1})
 await show()
 await testRun()""")
s=s.replace("dialog.showErrorBox('启动失败','请检查程序包是否完整。');","")
s+='\n'+Path(__file__).with_name('qa.part').read_text('utf-8')
(q/'main.js').write_text(s,'utf-8')
