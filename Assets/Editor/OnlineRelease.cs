using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using ZombieSurvival.Networking;
namespace ZombieSurvival.Editor
{
    public static class OnlineRelease
    {
        public const string WindowsFolder="Builds/ZombieSurvival2D-Online-Windows";
        public const string WebFolder="Builds/ZombieSurvival2D-Web";
        [MenuItem("Tools/Zombie Survival/Build Online Windows")]
        public static void BuildWindows()=>StreetReleaseBuild.BuildPackage(WindowsFolder,"Documentation/ONLINE_WINDOWS_BUILD_RESULTS.txt");
        [MenuItem("Tools/Zombie Survival/Validate Relay Internet Connection")]
        public static async void ValidateRelay()
        {
            var folder=Path.GetFullPath("Temp/RelayProbe-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(folder);
            var processes=new System.Collections.Generic.List<Process>();
            var report="Documentation/ONLINE_RELAY_RESULTS.txt";
            File.WriteAllText(report,DateTimeOffset.Now.ToString("O")+"\nRUNNING: "+folder+"\n");
            try
            {
                foreach(var role in new[]{"host","client"})
                {
                    var start=new ProcessStartInfo(Path.GetFullPath(WindowsFolder+"/ZombieSurvival2D.exe"),
                        "-batchmode -nographics --zs-relay-test "+role+" --zs-relay-folder \""+folder+"\" -logFile \""+folder+"/"+role+".log\"")
                        {UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden};
                    processes.Add(Process.Start(start));
                }
                var until=DateTime.UtcNow.AddSeconds(250);
                while((!File.Exists(folder+"/host.json")||!File.Exists(folder+"/client.json"))&&DateTime.UtcNow<until)await Task.Delay(250);
                var output=new System.Text.StringBuilder(DateTimeOffset.Now.ToString("O")+"\n");
                foreach(var role in new[]{"host","client"})
                {
                    var file=folder+"/"+role+".json";if(!File.Exists(file))throw new Exception("No report from "+role+". See "+folder);
                    var json=File.ReadAllText(file);output.AppendLine(json);
                    var result=JsonUtility.FromJson<RelayConnectionProbe.Report>(json);
                    if(!result.success)throw new Exception(role+": "+result.detail+". See "+folder);
                }
                output.AppendLine("RELAY INTERNET PASSED: host and client communicate through Relay, including map checksum, ready state and live match snapshots. Protocol is recorded in each process report.");
                File.WriteAllText(report,output.ToString());UnityEngine.Debug.Log(output.ToString());
            }
            catch(Exception e){File.AppendAllText(report,"RELAY INTERNET FAILED: "+e.Message+"\n");UnityEngine.Debug.LogWarning(e.Message);}
            finally{foreach(var p in processes){try{if(!p.HasExited)p.Kill();p.Dispose();}catch{} }}
        }
        [MenuItem("Tools/Zombie Survival/Build Web for itch.io")]
        public static void BuildWeb()
        {
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL,BuildTarget.WebGL))throw new Exception("Install Web Build Support in Unity Hub first");
            var compression=PlayerSettings.WebGL.compressionFormat;var fallback=PlayerSettings.WebGL.decompressionFallback;
            var background=PlayerSettings.runInBackground;
            try
            {
                PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;PlayerSettings.WebGL.decompressionFallback=false;PlayerSettings.runInBackground=true;
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes=new[]{CompleteProjectGenerator.Root+"/Scenes/MainMenu.unity",CompleteProjectGenerator.Root+"/Scenes/NetworkTest.unity",CompleteProjectGenerator.Root+"/Scenes/LocalTest.unity"},
                    target=BuildTarget.WebGL,locationPathName=WebFolder,options=BuildOptions.None
                });
                if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Web build failed: "+report.summary.result);
                var credits=Path.Combine(WebFolder,"Audio-Credits");Directory.CreateDirectory(credits);
                foreach(var file in Directory.GetFiles("Assets/Resources/ActionAudio","*.txt"))File.Copy(file,Path.Combine(credits,Path.GetFileName(file)),true);
                var zip=WebFolder+"-itch.zip";var pending=zip+".pending";if(File.Exists(pending))File.Delete(pending);
                ZipFile.CreateFromDirectory(WebFolder,pending,System.IO.Compression.CompressionLevel.Optimal,false);File.Copy(pending,zip,true);File.Delete(pending);
                File.WriteAllText("Documentation/ONLINE_WEB_BUILD_RESULTS.txt",DateTimeOffset.Now.ToString("O")+"\nWEB BUILD PASSED\nitch.io ZIP: "+zip+"\nindex.html at archive root; original data and WASM files served without precompression.\n");
            }
            finally{PlayerSettings.WebGL.compressionFormat=compression;PlayerSettings.WebGL.decompressionFallback=fallback;PlayerSettings.runInBackground=background;}
        }
    }
}
