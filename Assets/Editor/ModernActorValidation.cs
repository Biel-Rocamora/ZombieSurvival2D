using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using ZombieSurvival.Presentation;
using ZombieSurvival.Maps;
using ZombieSurvival.Gameplay;
using ZombieSurvival.Zombies;
using Object=UnityEngine.Object;
namespace ZombieSurvival.Editor
{
    public static class ModernActorValidation
    {
        [MenuItem("Tools/Zombie Survival/Build Feet and Audio Windows and ZIP")]
        public static void BuildFeetAndAudio()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)throw new Exception("Wait for Edit Mode and script compilation");
            Validate();ActionAudioValidation.Validate();
            StreetReleaseBuild.BuildPackage("Builds/ZombieSurvival2D-Pies-y-Sonidos-LAN","Documentation/FEET_AUDIO_BUILD_RESULTS.txt");
        }
        [MenuItem("Tools/Zombie Survival/Build Modern Actors Windows and ZIP")]
        public static void Build()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)throw new Exception("Wait for Edit Mode and script compilation");
            Validate();StreetReleaseBuild.BuildPackage("Builds/ZombieSurvival2D-Personajes-Articulados-LAN","Documentation/ARTICULATED_ACTORS_BUILD_RESULTS.txt");
        }
        [MenuItem("Tools/Zombie Survival/Validate Modern Actors")]
        public static void Validate()
        {
            var report=new System.Text.StringBuilder(DateTimeOffset.Now.ToString("O")+"\n");
            var output="Documentation/ArticulatedActorPreviews";Directory.CreateDirectory(output);
            var root=new GameObject("Articulated actor validation");var view=new GameObject("Actor test camera",typeof(Camera));
            var camera=view.GetComponent<Camera>();camera.orthographic=true;camera.orthographicSize=1.9f;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=IllustratedArt.Hex(0x505A52);camera.cullingMask=1<<30;camera.transform.position=Vector3.back*10;
            var material=Resources.Load<PresentationLibrary>("PresentationLibrary").material;
            var rigs=new List<ModernActorRig>();var errors=new List<string>();
            Application.LogCallback capture=(message,stack,type)=>{if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(message);};Application.logMessageReceived+=capture;
            try
            {
                for(var i=0;i<10;i++)
                {
                    var host=new GameObject("Identity "+i,typeof(CircleCollider2D));host.transform.SetParent(root.transform,false);
                    host.transform.position=new Vector3((i%5-2)*1.25f,i<5?0.7f:-0.7f);
                    var skin=new GameObject("Independent body parts");skin.layer=30;skin.transform.SetParent(host.transform,false);
                    var rig=skin.AddComponent<ModernActorRig>();rig.Configure(material,i>=4,(ZombieKind)Mathf.Max(0,i-4),i+1);rigs.Add(rig);
                    if(i<4)
                    {
                        var gun=new GameObject("Held weapon",typeof(SpriteRenderer));gun.layer=30;gun.transform.SetParent(host.transform,false);gun.transform.localPosition=new Vector3(0.18f,0.35f);gun.transform.localScale=Vector3.one*0.85f;
                        var display=gun.GetComponent<SpriteRenderer>();display.sprite=IllustratedArt.Weapon(Resources.Load<ShopCatalog>("ShopCatalog").Weapon("M1911"));display.sharedMaterial=material;display.sortingOrder=6;
                        rig.SetWeaponAnchors(new Vector2(0.18f,0.18f),new Vector2(0.12f,0.23f),false);
                    }
                    if(rig.GetComponent<MeshFilter>()!=null||rig.GetComponentsInChildren<SpriteRenderer>().Length!=16)throw new Exception("Portrait deformation or incomplete articulation remains");
                    var position=host.transform.position;var radius=host.GetComponent<CircleCollider2D>().radius;
                    foreach(ActorPose pose in Enum.GetValues(typeof(ActorPose)))
                    {
                        for(var step=0;step<12;step++)rig.Animate(1f/60,Vector2.zero,0,pose,1-step/12f,i>=4,(ZombieKind)Mathf.Max(0,i-4),false,Color.white);
                        if(host.transform.position!=position||host.GetComponent<CircleCollider2D>().radius!=radius)throw new Exception("Cosmetic pose moved physics");
                        foreach(var p in rig.GetComponentsInChildren<Transform>())if(float.IsNaN(p.localPosition.x)||float.IsNaN(p.localScale.x))throw new Exception("Invalid bone transform");
                    }
                    for(var step=0;step<30;step++)rig.Animate(1f/60,Vector2.zero,0,ActorPose.Idle,0,i>=4,(ZombieKind)Mathf.Max(0,i-4),false,Color.white);
                }
                Capture(camera,output+"/Cenital-Identities.png");
                for(var i=1;i<rigs.Count;i++)rigs[i].transform.parent.gameObject.SetActive(false);
                var test=rigs[0];var actor=test.transform.parent;actor.position=Vector3.zero;actor.rotation=Quaternion.identity;test.ResetFeet();
                var contactChecks=0;
                foreach(var speed in new[]{2.5f,4.5f,6.5f})foreach(var direction in new[]{Vector2.up,Vector2.down,Vector2.left,Vector2.right,new Vector2(1,1).normalized})
                {
                    actor.position=Vector3.zero;actor.rotation=Quaternion.identity;test.ResetFeet();
                    for(var frame=0;frame<100;frame++)
                    {
                        var oldLeft=test.LeftFootWorld;var oldRight=test.RightFootWorld;var plantedLeft=test.LeftFootPlanted;var plantedRight=test.RightFootPlanted;
                        actor.position+=(Vector3)(direction*speed/60);
                        test.Animate(1f/60,direction*speed,speed/60,speed>5?ActorPose.Run:ActorPose.Walk,0,false,ZombieKind.Normal,false,Color.white);
                        if(test.LeftToeForward<0.7f||test.RightToeForward<0.7f)throw new Exception("Toes face backwards while moving");
                        if(Mathf.Abs(Mathf.DeltaAngle(0,test.TorsoYaw))>0.001f||test.transform.localScale!=Vector3.one||test.transform.localRotation!=Quaternion.identity)throw new Exception("Standing body leans or spins independently of aim");
                        if(frame>20)
                        {
                            if(plantedLeft&&test.LeftFootPlanted){contactChecks++;if(Vector2.Distance(oldLeft,test.LeftFootWorld)>0.002f)throw new Exception("Planted left foot slides: "+speed+" "+direction+" "+Vector2.Distance(oldLeft,test.LeftFootWorld));}
                            if(plantedRight&&test.RightFootPlanted){contactChecks++;if(Vector2.Distance(oldRight,test.RightFootWorld)>0.002f)throw new Exception("Planted right foot slides: "+speed+" "+direction);}
                        }
                    }
                }
                actor.position=Vector3.zero;actor.rotation=Quaternion.identity;test.ResetFeet();
                for(var i=0;i<360;i+=15)
                {
                    actor.rotation=Quaternion.Euler(0,0,i);test.Animate(1f/60,Vector2.zero,0,ActorPose.Aim,0,false,ZombieKind.Normal,false,Color.white);
                    if(test.LeftToeForward<0.7f||test.RightToeForward<0.7f)throw new Exception("Toes face backwards while turning");
                    if(Mathf.Abs(Mathf.DeltaAngle(0,test.TorsoYaw))>0.001f)throw new Exception("Aim rotation twists the torso");
                    if(Vector2.Distance(test.RightHandLocal,new Vector2(0.18f,0.18f))>0.001f)throw new Exception("Grip detached from weapon");
                }
                actor.rotation=Quaternion.identity;test.ResetFeet();camera.transform.position=Vector3.back*10;camera.orthographicSize=0.85f;
                test.Animate(1f/60,Vector2.zero,0,ActorPose.Idle,0,false,ZombieKind.Normal,false,Color.white);
                if(actor.InverseTransformPoint(test.LeftFootWorld).y<0||actor.InverseTransformPoint(test.RightFootWorld).y<0)throw new Exception("Idle feet sit behind the torso");
                Capture(camera,output+"/Player-Cenital.png");
                var city=MapLayoutGenerator.Generate(7319,theme:MapTheme.City);
                var ground=new GameObject("Preview streets");ground.transform.SetParent(root.transform,false);
                var builder=ground.AddComponent<TilemapBuilder>();builder.Configure(null,null,material);builder.Build(city);
                foreach(var child in ground.GetComponentsInChildren<Transform>())child.gameObject.layer=30;
                actor.position=city.World(new Vector2Int(city.width/3,city.height/3));test.ResetFeet();
                Directory.CreateDirectory(output+"/Motion");
                for(var frame=0;frame<78;frame++)
                {
                    var section=frame/20;var velocity=section==0?Vector2.up*4.5f:section==1?Vector2.right*4.5f:section==2?Vector2.down*4.5f:Vector2.zero;
                    if(section==3)actor.rotation=Quaternion.Euler(0,0,(frame-60)*20);
                    actor.position+=(Vector3)(velocity/30);var local=actor.InverseTransformDirection(velocity);
                    test.Animate(1f/30,local,velocity.magnitude/30,velocity.sqrMagnitude>0?ActorPose.Walk:ActorPose.Aim,0,false,ZombieKind.Normal,false,Color.white);
                    camera.transform.position=actor.position+Vector3.back*10;
                    Capture(camera,output+"/Motion/"+frame.ToString("D3")+".png",480,360);
                }
                if(errors.Count!=0)throw new Exception(string.Join("\n",errors));
                report.AppendLine("PASS: four survivor palettes and six zombie forms; 16 independent parts; ten poses; no portrait mesh or physics changes.");
                report.AppendLine("PASS: forward/backward/strafe/diagonal at 2.5, 4.5 and 6.5 units/s; "+contactChecks+" planted-foot contacts; aim stays upright through 360 degrees; hand remains at the weapon grip.");
                report.AppendLine("ARTICULATED ACTORS PASSED");Debug.Log(report.ToString());
            }
            catch(Exception e){report.AppendLine("ARTICULATED ACTORS FAILED: "+e);throw;}
            finally{Object.DestroyImmediate(root);Object.DestroyImmediate(view);Application.logMessageReceived-=capture;File.WriteAllText("Documentation/ARTICULATED_ACTORS_RESULTS.txt",report.ToString());}
        }
        public static void CaptureGameplay(Camera camera){Directory.CreateDirectory("Documentation/ArticulatedActorPreviews");Capture(camera,"Documentation/ArticulatedActorPreviews/Gameplay.png");}
        private static void Capture(Camera camera,string path,int width=1600,int height=900)
        {
            var active=RenderTexture.active;var previous=camera.targetTexture;var rect=camera.rect;var aspect=camera.aspect;
            var target=new RenderTexture(width,height,24);var image=new Texture2D(width,height,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.rect=new Rect(0,0,1,1);camera.aspect=width/(float)height;camera.Render();RenderTexture.active=target;image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());}
            finally{camera.targetTexture=previous;camera.rect=rect;camera.aspect=aspect;RenderTexture.active=active;target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(image);}
        }
    }
}
