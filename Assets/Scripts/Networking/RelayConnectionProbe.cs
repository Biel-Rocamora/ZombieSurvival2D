#if UNITY_EDITOR || UNITY_STANDALONE_WIN
using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Services.Authentication;
namespace ZombieSurvival.Networking
{
    // Runs only in the explicitly requested release validation processes.
    public sealed class RelayConnectionProbe : MonoBehaviour
    {
        [Serializable] public sealed class Report { public bool success;public string detail,checksum,role;public int players; }
        private NetworkGameManager game;
        private string role,folder;
        private bool started,finished;
        private float deadline,settled,quitAt,nextLog,nextReady;
        private static string Argument(string key)
        {var args=Environment.GetCommandLineArgs();var i=Array.IndexOf(args,key);return i>=0&&i+1<args.Length?args[i+1]:null;}
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartProbe()
        {
            var role=Argument("--zs-relay-test");if(role!="host"&&role!="client")return;
            var obj=new GameObject("Relay release validation");DontDestroyOnLoad(obj);
            var probe=obj.AddComponent<RelayConnectionProbe>();probe.role=role;probe.folder=Argument("--zs-relay-folder");
            Directory.CreateDirectory(probe.folder);probe.deadline=Time.realtimeSinceStartup+180;Application.runInBackground=true;
            SceneManager.LoadScene("NetworkTest");
        }
        private async void Begin(string code)
        {
            started=true;
            try
            {
                NetworkSessionManager.AuthenticationProfile="zs-relay-probe-"+role;
                if(!await game.Session.StartOnlineAsync(role=="host",code,"Prueba "+role)){Finish(false,game.Session.Status);return;}
                if(role=="host")Publish("join.code",game.Session.JoinCode);
            }
            catch(Exception e){Finish(false,e.GetType().Name+": "+e.Message);}
        }
        private void Update()
        {
            if(finished){if(Time.realtimeSinceStartup>quitAt)Application.Quit();return;}
            if(Time.realtimeSinceStartup>deadline){Finish(false,"Timeout: "+game?.Session.Status);return;}
            if(game==null)game=FindAnyObjectByType<NetworkGameManager>();if(game==null)return;
            if(Time.realtimeSinceStartup>nextLog)
            {
                nextLog=Time.realtimeSinceStartup+10;
                Debug.Log("Relay probe "+role+": "+game.Session.Status+"; players="+game.Players.Count+"; local="+game.Session.Manager.LocalClientId+"; ready="+string.Join(",",game.Players.Values.Select(p=>p.OwnerId+":"+p.State.ready))+"; connected="+game.Session.Manager.IsConnectedClient+"; playing="+game.IsPlaying);
            }
            if(!started)
            {
                var file=Path.Combine(folder,"join.code");
                if(role=="host")Begin("");else if(File.Exists(file)){try{Begin(File.ReadAllText(file));}catch(IOException){}}return;
            }
            if(!game.IsPlaying&&game.LocalPlayer!=null&&!game.LocalPlayer.State.ready&&Time.realtimeSinceStartup>=nextReady)
            {nextReady=Time.realtimeSinceStartup+1;game.Ready(true);}
            if(role=="host"&&!game.IsPlaying)game.TryStartMatch();
            if(!game.IsPlaying||game.Players.Count!=2||game.Map==null||game.Wave==null)return;
            if(settled==0)settled=Time.realtimeSinceStartup;
            if(Time.realtimeSinceStartup-settled<3)return;
            var mine=Path.Combine(folder,role+".ready");if(!File.Exists(mine))Publish(role+".ready",game.Map.Checksum());
            var other=Path.Combine(folder,(role=="host"?"client":"host")+".ready");
            if(File.Exists(other))Finish(File.ReadAllText(other)==game.Map.Checksum(),"Relay: two players, ready lobby, live match, matching map and wave snapshots");
        }
        private void Publish(string name,string text)
        {var pending=Path.Combine(folder,name+".pending");File.WriteAllText(pending,text);File.Move(pending,Path.Combine(folder,name));}
        private void Finish(bool ok,string detail)
        {
            if(finished)return;finished=true;quitAt=Time.realtimeSinceStartup+2;
            var protocol=game?.Session.GetComponent<Unity.Netcode.Transports.UTP.UnityTransport>().UseWebSockets==true?"WSS":"DTLS";
            Publish(role+".json",JsonUtility.ToJson(new Report{success=ok,detail=detail+" ["+protocol+"]",role=role,checksum=game?.Map?.Checksum(),players=game?.Players.Count??0},true));
        }
    }
}
#endif
