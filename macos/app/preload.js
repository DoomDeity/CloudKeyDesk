const {contextBridge,ipcRenderer}=require('electron')
contextBridge.exposeInMainWorld('desk',{
 call:(cmd,params)=>ipcRenderer.invoke('desk',cmd,params),
 dirty:state=>ipcRenderer.send('dirty',state)
})
