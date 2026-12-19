using UnityEngine;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Presentation
{
    // Rigid articulated pieces and planted feet; gameplay geometry is never animated.
    public sealed class ModernActorRig : MonoBehaviour
    {
        private sealed class Foot { public Vector2 world,from,to; public float yaw,fromYaw,toYaw,progress; public bool swinging; }
        private readonly Foot[] feet={new Foot(),new Foot()};
        private readonly SpriteRenderer[] thighs=new SpriteRenderer[2],shins=new SpriteRenderer[2],boots=new SpriteRenderer[2];
        private readonly SpriteRenderer[] upper=new SpriteRenderer[2],lower=new SpriteRenderer[2],hands=new SpriteRenderer[2];
        private SpriteRenderer torso,head,pack,badge;
        private Transform actor;
        private Material material;
        private bool infected,initialized,melee;
        private ZombieKind kind;
        private int style=-1,nextFoot;
        private float width=1,age,hipYaw,death,stepDuration;
        private Vector2 grip=new Vector2(0.18f,0.18f),support=new Vector2(0.12f,0.32f);
        public Sprite Source=>torso!=null?torso.sprite:null;
        public int PartCount=>16;
        public Vector2 LeftFootWorld=>actor.TransformPoint(boots[0].transform.localPosition);
        public Vector2 RightFootWorld=>actor.TransformPoint(boots[1].transform.localPosition);
        public bool LeftFootPlanted=>!feet[0].swinging;
        public bool RightFootPlanted=>!feet[1].swinging;
        public Vector2 RightHandLocal=>hands[1].transform.localPosition;
        public float TorsoYaw=>torso.transform.localEulerAngles.z;
        public float LeftToeForward=>Vector2.Dot(boots[0].transform.up,actor.up);
        public float RightToeForward=>Vector2.Dot(boots[1].transform.up,actor.up);

        public void Configure(Material sharedMaterial,bool zombie,ZombieKind type,int number)
        {
            material=sharedMaterial;infected=zombie;kind=type;actor=transform.parent!=null?transform.parent:transform;
            var wanted=OverheadActorParts.Style(zombie,type,number);if(style==wanted)return;style=wanted;
            width=zombie?type==ZombieKind.Tank?1.22f:type==ZombieKind.Boss?1.32f:type==ZombieKind.Runner?0.86f:type==ZombieKind.Explosive?1.15f:1:1;
            if(torso==null)
            {
                for(var i=0;i<2;i++)
                {
                    thighs[i]=Piece("Thigh",OverheadActorParts.Part.Thigh,3);shins[i]=Piece("Shin",OverheadActorParts.Part.Shin,3);
                    boots[i]=Piece("Boot",OverheadActorParts.Part.Boot,2);upper[i]=Piece("Sleeve",OverheadActorParts.Part.UpperArm,5);
                    lower[i]=Piece("Forearm",OverheadActorParts.Part.Forearm,7);hands[i]=Piece("Hand",OverheadActorParts.Part.Hand,9);hands[i].flipX=i==1;
                }
                pack=Piece("Pack",OverheadActorParts.Part.Pack,4);torso=Piece("Torso",OverheadActorParts.Part.Torso,5);
                head=Piece("Head",OverheadActorParts.Part.Head,8);badge=Piece("Shoulder patch",OverheadActorParts.Part.Badge,6);
            }
            else
            {
                for(var i=0;i<2;i++){SetSprite(thighs[i],OverheadActorParts.Part.Thigh);SetSprite(shins[i],OverheadActorParts.Part.Shin);SetSprite(boots[i],OverheadActorParts.Part.Boot);SetSprite(upper[i],OverheadActorParts.Part.UpperArm);SetSprite(lower[i],OverheadActorParts.Part.Forearm);SetSprite(hands[i],OverheadActorParts.Part.Hand);}
                SetSprite(pack,OverheadActorParts.Part.Pack);SetSprite(torso,OverheadActorParts.Part.Torso);SetSprite(head,OverheadActorParts.Part.Head);SetSprite(badge,OverheadActorParts.Part.Badge);
            }
            pack.enabled=!infected||kind==ZombieKind.Explosive;badge.enabled=!infected;initialized=false;
            Animate(1f/60,Vector2.zero,0,ActorPose.Idle,0,infected,kind,true,Color.white);
        }
        public void SetWeaponAnchors(Vector2 rightGrip,Vector2 leftSupport,bool knife){grip=rightGrip;support=leftSupport;melee=knife;}
        public void Animate(float seconds,Vector2 localVelocity,float distance,ActorPose pose,float action,bool zombie,ZombieKind type,bool reduced,Color tint)
        {
            if(torso==null||seconds<=0)return;age+=seconds;
            // Exactly follow aim. No global lean, rocking, scaling or portrait deformation.
            transform.localPosition=Vector3.zero;transform.localRotation=Quaternion.identity;transform.localScale=Vector3.one;
            var speed=localVelocity.magnitude;var dead=pose==ActorPose.Dead;death=Mathf.MoveTowards(death,dead?1:0,seconds*5);
            var moveAngle=speed>0.05f?Vector2.SignedAngle(Vector2.up,localVelocity):0;
            if(Mathf.Abs(moveAngle)>90)moveAngle=Mathf.DeltaAngle(180,moveAngle);
            hipYaw=Mathf.LerpAngle(hipYaw,Mathf.Clamp(moveAngle,-45,45),1-Mathf.Exp(-seconds*12));
            if(!initialized||distance>1)ResetFeet();
            if(!dead&&pose!=ActorPose.Dodge)StepFeet(seconds,localVelocity);else if(pose==ActorPose.Dodge)ResetFeet();
            var breath=reduced||dead?0:Mathf.Sin(age*(infected?2.1f:1.9f))*0.0025f;
            var recoil=pose==ActorPose.Fire&&!infected?action*0.025f:0;
            Place(pack,new Vector2(0,-0.11f),new Vector2(0.43f*width,0.18f),0,tint);
            Place(torso,new Vector2(0,-recoil),new Vector2(0.74f*width,0.37f+breath),0,tint);
            Place(head,new Vector2(0,0.055f-recoil),Vector2.one*(infected&&kind==ZombieKind.Boss?0.35f:0.32f),0,tint);
            Place(badge,new Vector2(-0.24f*width,0.015f),new Vector2(0.12f,0.065f),-10,tint);
            for(var i=0;i<2;i++)
            {
                var side=i==0?-1f:1f;var hip=Rotate(new Vector2(side*0.11f,-0.10f),hipYaw);
                var foot=(Vector2)actor.InverseTransformPoint(feet[i].world);foot=hip+Vector2.ClampMagnitude(foot-hip,0.70f);
                var vector=foot-hip;var knee=hip+vector*0.53f+new Vector2(-vector.y,vector.x).normalized*side*Mathf.Min(0.035f,vector.magnitude*0.15f);
                Link(thighs[i],hip,knee,0.16f*width,tint);Link(shins[i],knee,foot,0.13f*width,tint);
                var lift=feet[i].swinging?Mathf.Sin(feet[i].progress*Mathf.PI):0;
                // Keep the planted position, but pivot the shoe with the body during aim turns.
                var toeYaw=Mathf.Clamp(Mathf.DeltaAngle(actor.eulerAngles.z,feet[i].yaw),-45,45);
                Place(boots[i],foot,new Vector2(0.16f,0.25f)*(1+lift*0.05f),toeYaw,tint);
                var shoulder=new Vector2(side*0.24f*width,-0.015f-recoil);Vector2 hand;
                if(infected)
                {
                    var attack=pose==ActorPose.Fire?Mathf.Sin(Mathf.Clamp01(action)*Mathf.PI):0;
                    var drag=Mathf.Sin(age*2.2f+side)*(!reduced&&speed>0.1f?0.018f:0);
                    hand=new Vector2(side*(0.25f+attack*0.035f)*width,0.27f+attack*0.13f+drag);
                }
                else
                {
                    hand=i==1?grip:support;
                    if(i==0&&pose==ActorPose.Reload)hand=Vector2.Lerp(hand,new Vector2(-0.16f,-0.07f),Mathf.Pow(Mathf.Sin(Mathf.Clamp01(action)*Mathf.PI),2));
                    if(i==0&&melee)hand=new Vector2(-0.15f,0.23f);
                }
                if(dead)hand=Vector2.Lerp(hand,new Vector2(side*0.39f,0.02f),death);
                var elbow=Elbow(shoulder,hand,0.25f*width,0.25f*width,-side);
                Link(upper[i],shoulder,elbow,0.19f*width,tint);Link(lower[i],elbow,hand,0.13f*width,tint);
                Place(hands[i],hand,new Vector2(0.12f,0.13f)*width,infected?side*-12:0,tint);
            }
        }
        private void StepFeet(float seconds,Vector2 localVelocity)
        {
            var speed=localVelocity.magnitude;var velocity=(Vector2)actor.TransformDirection(localVelocity);
            if(!feet[0].swinging&&!feet[1].swinging)
            {
                for(var offset=0;offset<2;offset++)
                {
                    var i=(nextFoot+offset)%2;var goal=Stance(i);
                    if(Vector2.Distance(feet[i].world,goal)<(speed>0.1f?0.10f:0.045f))continue;
                    var f=feet[i];f.swinging=true;f.progress=0;f.from=f.world;stepDuration=Mathf.Clamp(0.45f/(speed+0.75f),0.055f,0.18f);
                    f.to=goal+Vector2.ClampMagnitude(velocity*stepDuration*1.3f,0.46f);f.fromYaw=f.yaw;f.toYaw=actor.eulerAngles.z+hipYaw;nextFoot=1-i;break;
                }
            }
            foreach(var f in feet)if(f.swinging)
            {
                f.progress=Mathf.Min(1,f.progress+seconds/stepDuration);var t=Mathf.SmoothStep(0,1,f.progress);
                f.world=Vector2.Lerp(f.from,f.to,t);f.yaw=Mathf.LerpAngle(f.fromYaw,f.toYaw,t);if(f.progress>=1)f.swinging=false;
            }
        }
        public void ResetFeet(){for(var i=0;i<2;i++){feet[i].world=Stance(i);feet[i].yaw=actor.eulerAngles.z+hipYaw;feet[i].swinging=false;}initialized=true;nextFoot=0;}
        private Vector2 Stance(int i)=>actor.TransformPoint(Rotate(new Vector2((i==0?-1:1)*0.17f,0.10f),hipYaw));
        private static Vector2 Rotate(Vector2 p,float degrees){var r=degrees*Mathf.Deg2Rad;return new Vector2(p.x*Mathf.Cos(r)-p.y*Mathf.Sin(r),p.x*Mathf.Sin(r)+p.y*Mathf.Cos(r));}
        private static Vector2 Elbow(Vector2 a,Vector2 b,float first,float second,float bend)
        {
            var d=b-a;var length=Mathf.Clamp(d.magnitude,0.001f,first+second-0.001f);var direction=d.normalized;
            var projection=(first*first-second*second+length*length)/(2*length);
            return a+direction*projection+new Vector2(-direction.y,direction.x)*bend*Mathf.Sqrt(Mathf.Max(0,first*first-projection*projection));
        }
        private SpriteRenderer Piece(string name,OverheadActorParts.Part part,int order)
        {
            var obj=new GameObject(name,typeof(SpriteRenderer));obj.layer=gameObject.layer;obj.transform.SetParent(transform,false);
            var r=obj.GetComponent<SpriteRenderer>();r.sprite=OverheadActorParts.Get(style,part);r.sharedMaterial=material;r.sortingOrder=order;return r;
        }
        private void SetSprite(SpriteRenderer r,OverheadActorParts.Part part)=>r.sprite=OverheadActorParts.Get(style,part);
        private void Link(SpriteRenderer r,Vector2 a,Vector2 b,float thickness,Color tint){var d=b-a;Place(r,(a+b)*0.5f,new Vector2(thickness,Mathf.Max(0.025f,d.magnitude)+0.04f),Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg-90,tint);}
        private void Place(SpriteRenderer r,Vector2 position,Vector2 size,float yaw,Color tint)
        {
            r.transform.localPosition=Rotate(position,death*70);r.transform.localRotation=Quaternion.Euler(0,0,yaw+death*70);
            r.transform.localScale=new Vector3(size.x/r.sprite.bounds.size.x,size.y/r.sprite.bounds.size.y,1);
            r.color=death>0?Color.Lerp(tint,new Color(0.62f,0.58f,0.52f,0.75f),death):tint;
        }
    }
}
