using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using ZombieSurvival.Maps;
using ZombieSurvival.Player;
using ZombieSurvival.Weapons;
namespace ZombieSurvival.Gameplay
{
 public sealed class AmmoSupplyWorld : MonoBehaviour
 {
  private static readonly Dictionary<Scene, AmmoSupplyWorld> worlds = new Dictionary<Scene, AmmoSupplyWorld>();
  private readonly List<Vector2> points = new List<Vector2>(); private readonly Dictionary<GameObject,float> next = new Dictionary<GameObject,float>();
  private Func<IEnumerable<GameObject>> actors; private Func<bool> playing; private bool authority; private GameObject visuals;
  public int Collected { get; private set; }
  public static AmmoSupplyWorld For(Scene scene) => worlds.TryGetValue(scene,out var value) ? value : null;
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Reset() => worlds.Clear();
  public float Nearest(Vector2 point) { var best = float.PositiveInfinity; foreach(var station in points) best = Mathf.Min(best,Vector2.Distance(station,point)); return best; }
  public void ResetRound() { next.Clear(); Collected=0; }
  public void Configure(MapDescription map,bool server,Func<bool> running,Func<IEnumerable<GameObject>> players)
  {
   worlds[gameObject.scene]=this; authority=server; playing=running; actors=players; points.Clear(); ResetRound();
   foreach(var cell in map.playerSpawns) points.Add(map.World(cell));
   foreach(var room in map.rooms) { var cell=new Vector2Int(room.x+room.width/2,room.y+room.height/2); if(map.Open(cell.x,cell.y)&&points.TrueForAll(p=>Vector2.Distance(p,map.World(cell))>8)) points.Add(map.World(cell)); }
   if(visuals!=null) { visuals.SetActive(false); Destroy(visuals); } visuals=new GameObject("Ammo supply stations"); visuals.transform.SetParent(transform,true);
   foreach(var point in points) { var obj=new GameObject("Municion gratuita",typeof(SpriteRenderer)); obj.transform.SetParent(visuals.transform,true); obj.transform.position=point; var renderer=obj.GetComponent<SpriteRenderer>(); renderer.sprite=Presentation.IllustratedArt.Station(false); renderer.sortingOrder=4; }
  }
  public int TryCollect(GameObject actor,float now)
  {
   if(!authority||actor==null||playing==null||!playing()||actor.GetComponent<PlayerHealth>()?.IsAlive!=true||actor.scene!=gameObject.scene||next.TryGetValue(actor,out var deadline)&&now<deadline) return 0;
   var body=actor.GetComponent<Rigidbody2D>(); var position=body!=null&&body.simulated?body.position:(Vector2)actor.transform.position;
   if(Nearest(position)>1.1f)return 0;
   var inventory=actor.GetComponent<WeaponInventory>(); if(inventory==null)return 0; var added=0;
   for(var i=0;i<2;i++) { var state=inventory.At((WeaponSlot)i); if(state!=null&&!state.Data.IsMelee) added+=state.AddReserve(state.Data.magazineSize*2); }
   if(added>0) { next[actor]=now+20; Collected++; Presentation.PresentationSystem.Emit(actor,Presentation.Cue.Purchase,actor.transform.position); } return added;
  }
  private void Update() { if(!authority||actors==null||playing==null||!playing())return; foreach(var actor in actors())TryCollect(actor,Time.time); }
  private void OnGUI()
  {
   if(playing==null||!playing()||UI.MainMenuUI.InputBlocked)return;
   foreach(var camera in Camera.allCameras)if(camera.enabled&&camera.gameObject.scene==gameObject.scene) { var area=camera.pixelRect; foreach(var point in points) { var v=camera.WorldToViewportPoint(point); if(v.z>0&&v.x>0&&v.x<1&&v.y>0&&v.y<1)GUI.Label(new Rect(area.x+v.x*area.width-45,Screen.height-area.y-v.y*area.height-25,100,24),"MUNICION"); } }
  }
  private void OnDestroy() { if(worlds.TryGetValue(gameObject.scene,out var value)&&value==this)worlds.Remove(gameObject.scene); }
 }
}
