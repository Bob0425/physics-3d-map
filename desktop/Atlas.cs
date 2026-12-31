using System;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
[assembly:AssemblyTitle("物理立体知识地图")]
[assembly:AssemblyProduct("Physics 3D Map")]
[assembly:AssemblyVersion("1.0.0.0")]

internal static class Atlas {
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    static string Root, Work;
    const string Host = "physics.example";
    #if SOLID
    const string Edition="solid", Label="纯色版";
#else
    const string Edition="map", Label="地图版";
#endif
    static bool check;
    static int status = 1;
    static string report;
    [STAThread] static int Main(string[] args) {
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        check = args.Length==1 && args[0]=="--check";
        Root = Path.Combine(check ? Path.GetTempPath() : Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Physics3DMap");
        Work = Path.Combine(Root, "app-"+Guid.NewGuid().ToString("N"));
        report = Path.Combine(Path.GetTempPath(),"Physics3DMap-"+Edition+"-check.txt");
        try {
            if(check) File.WriteAllText(report,"Starting");
            Directory.CreateDirectory(Work);
            using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Atlas.zip"))
            using(var zip=new ZipArchive(stream,ZipArchiveMode.Read)) zip.ExtractToDirectory(Work);
            AppDomain.CurrentDomain.AssemblyResolve += (s,e) => {
                string n=new AssemblyName(e.Name).Name;
                return n=="Microsoft.Web.WebView2.Core" || n=="Microsoft.Web.WebView2.WinForms"
                     ? Assembly.Load(File.ReadAllBytes(Path.Combine(Work,n+".dll"))) : null;
            };
            Run();
        } catch(Exception e) { Fail(e); }
        finally {
            try { Directory.Delete(Work,true); } catch(IOException) {} catch(UnauthorizedAccessException) {}
        }
        return status;
    }
    static void Fail(Exception e) {
        status=1;
        if(check) File.WriteAllText(report,e.ToString());
        else MessageBox.Show("无法启动地图。请检查磁盘空间、写入权限以及 Microsoft Edge WebView2 运行时。\n\n"+e.Message,
                             "物理立体知识地图",MessageBoxButtons.OK,MessageBoxIcon.Error);
    }
    static void Run() {
        string native=Path.Combine(Root,"WebView2-1.0.3650.58");
        Directory.CreateDirectory(native);
        string loader=Path.Combine(native,"WebView2Loader.dll");
        try { File.Copy(Path.Combine(Work,"WebView2Loader.dll"),loader,false); }
        catch(IOException) { if(!File.Exists(loader)) throw; }
        CoreWebView2Environment.SetLoaderDllFolderPath(native);
        using(var frame=new Form())
        using(var view=new WebView2()) {
            frame.Text="物理立体知识地图 · "+Label;
            frame.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            frame.StartPosition=FormStartPosition.CenterScreen;
            frame.MinimumSize=new Size(680,480);
            frame.ClientSize=new Size(1280,800);
            if(check) {frame.ShowInTaskbar=false;frame.Opacity=0;}
            else frame.WindowState=FormWindowState.Maximized;
            view.Dock=DockStyle.Fill;
            frame.Controls.Add(view);
            frame.Shown+=async (s,e)=>{
                try {
                    var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(check?Work:Root,"Profile"));
                    await view.EnsureCoreWebView2Async(env);
                    var core=view.CoreWebView2;
                    core.SetVirtualHostNameToFolderMapping(Host,Path.Combine(Work,"site"),CoreWebView2HostResourceAccessKind.DenyCors);
                    core.Settings.AreHostObjectsAllowed=false;
                    core.Settings.IsWebMessageEnabled=false;
                    core.NavigationStarting+=(sender,a)=>{
                        Uri u;
                        a.Cancel=!Uri.TryCreate(a.Uri,UriKind.Absolute,out u)||u.Scheme!="https"||u.Host!=Host;
                    };
                    core.NewWindowRequested+=(sender,a)=>{
                        a.Handled=true;
                        Uri u;
                        if(a.IsUserInitiated && Uri.TryCreate(a.Uri,UriKind.Absolute,out u) && (u.Scheme=="https"||u.Scheme=="http"))
                            Process.Start(new ProcessStartInfo(u.AbsoluteUri){UseShellExecute=true});
                    };
                    core.NavigationCompleted+=async (sender,a)=>{
                        try {
                            if(!a.IsSuccess) throw new Exception(a.WebErrorStatus.ToString());
                            if(check) await Smoke(core);
                            status=0;
                        } catch(Exception ex){ Fail(ex); }
                        if(check || status!=0) frame.Close();
                    };
                    if(check) await core.AddScriptToExecuteOnDocumentCreatedAsync(
                        "window.testErrors=[];addEventListener('error',e=>window.testErrors.push(e.message))");
                    core.Navigate("https://"+Host+"/"+Edition+".html");
                } catch(Exception ex){ Fail(ex);frame.Close(); }
            };
            Application.Run(frame);
        }
    }
    static async Task Smoke(CoreWebView2 core) {
        await Task.Delay(1700);
        using(var fs=File.Create(Path.Combine(Path.GetTempPath(),"Physics3DMap-"+Edition+"-check.jpg")))
            await core.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Jpeg,fs);
        string result=await core.ExecuteScriptAsync(
            @"(()=>{const d=JSON.parse(document.getElementById('data').textContent);
            const ok=d.Q.length===1472 && !!d.pure===location.pathname.endsWith('solid.html') &&
                document.querySelector('#cv').width>0 && document.querySelector('#labs').children.length>0;
            window.passed=false;
            const testImage=async src=>{const im=new Image();im.src=src;await im.decode()};
            (async()=>{
              if(!d.pure) await testImage('pic/sea.webp');
              const images={};
              const accept=window.PK;window.PK=(k,o)=>{accept(k,o);Object.assign(images,o)};
              await Promise.all([0,35].map(k=>pack(k)));
              window.PK=accept;
              await testImage('data:image/webp;base64,'+Object.values(images)[0]);
              tgPaper(d.Q[0].i);
              document.querySelector('[data-tab=paper]').click();
              const paper=await new Promise((resolve,reject)=>{
                const original=HTMLAnchorElement.prototype.click;
                HTMLAnchorElement.prototype.click=function(){
                  HTMLAnchorElement.prototype.click=original;
                  fetch(this.href).then(r=>r.blob()).then(resolve,reject)
                };
                [...document.querySelectorAll('#paper button')].find(b=>b.textContent==='导出 Word').click();
              });
              document.querySelector('[data-tab=map]').click();
              const sig=new Uint8Array(await paper.slice(0,2).arrayBuffer());
              window.passed=paper.size>800 && sig[0]===80 && sig[1]===75;
            })().catch(e=>testErrors.push(String(e)));
            return ok})()");
        if(result!="true") throw new Exception("Map check: "+result);
        for(int i=0;i<80;i++){
            await Task.Delay(125);
            result=await core.ExecuteScriptAsync("window.passed && !testErrors.length");
            if(result=="true") break;
        }
        if(result!="true") throw new Exception("Question pack or DOCX error: "+await core.ExecuteScriptAsync("testErrors"));
        await core.ExecuteScriptAsync(@"(()=>{
            const stage=document.querySelector('#stage');
            const emit=(type,button,x,y)=>stage.dispatchEvent(new PointerEvent(type,
               {pointerId:44,bubbles:true,button,clientX:x,clientY:y}));
            window.dragTest=b=>{
                emit('pointerdown',b,245,172);
                for(let i=1;i<=8;i++)emit('pointermove',b,245+5*i,172+2*i);
                emit('pointerup',b,285,188);
            };
            const sample=document.createElement('canvas');sample.width=64;sample.height=40;
            const ctx=sample.getContext('2d');
            window.pose=()=>{
              ctx.drawImage(document.getElementById('cv'),0,0,64,40);
              return sample.toDataURL()
            };
            window.initialPose=pose();dragTest(0);
        })()");
        foreach(string action in new string[]{
            "dragTest(2)",
            "document.querySelector('#stage').dispatchEvent(new WheelEvent('wheel',{clientX:245,clientY:180,deltaY:-120}))",
            "void 0"}) {
            await Task.Delay(670);
            result=await core.ExecuteScriptAsync("window.initialPose!==pose() && pose().length>0 && !testErrors.length");
            if(result!="true") throw new Exception("Interaction check before "+action+": "+
                await core.ExecuteScriptAsync("[testErrors,document.visibilityState,innerWidth,innerHeight]"));
            await core.ExecuteScriptAsync("window.initialPose=pose();"+action);
        }
        result=await core.ExecuteScriptAsync(@"['how','der','train','paper','log','map'].every(t=>{
          document.querySelector('[data-tab='+t+']').click();
          return !document.getElementById('v-'+t).hidden})");
        if(result!="true") throw new Exception("Tab navigation failed");
        File.WriteAllText(report,"PASS: pan, rotation, wheel zoom, map, 1472 questions, WebP, JS question packs, DOCX, six tabs");
    }
}
