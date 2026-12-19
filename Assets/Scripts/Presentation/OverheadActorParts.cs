using UnityEngine;
using ZombieSurvival.Zombies;
namespace ZombieSurvival.Presentation
{
    // Rigid pieces drawn for a vertical camera; no full-body photograph or portrait.
    public static class OverheadActorParts
    {
        public enum Part { Torso, Head, UpperArm, Forearm, Hand, Thigh, Shin, Boot, Pack, Badge }
        private static readonly Sprite[,] sprites=new Sprite[10,10];
        private static Texture2D atlas;
        private static Color C(uint value)=>IllustratedArt.Hex(value);
        private static readonly Color Ink=C(0x263332),Metal=C(0x9BA499),Stitch=C(0xB5B09A);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset(){atlas=null;System.Array.Clear(sprites,0,sprites.Length);}
        public static int Style(bool infected,ZombieKind kind,int number)=>infected?4+(int)kind:Mathf.Clamp(number-1,0,3);
        public static Sprite Get(int style,Part part){if(atlas==null)Prepare();return sprites[Mathf.Clamp(style,0,9),(int)part];}
        private static void Prepare()
        {
            var sources=new Texture2D[100];var original=new Sprite[100];
            for(var style=0;style<10;style++)for(var part=0;part<10;part++){var i=style*10+part;original[i]=Draw(style,(Part)part);sources[i]=original[i].texture;}
            atlas=new Texture2D(2,2,TextureFormat.RGBA32,false){name="Cenital articulated materials",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.DontSave};
            var regions=atlas.PackTextures(sources,4,2048,false);
            for(var style=0;style<10;style++)for(var part=0;part<10;part++)
            {
                var i=style*10+part;var uv=regions[i];var rect=new Rect(uv.x*atlas.width,uv.y*atlas.height,uv.width*atlas.width,uv.height*atlas.height);
                sprites[style,part]=Sprite.Create(atlas,rect,Vector2.one*0.5f,rect.width/original[i].bounds.size.x,0,SpriteMeshType.FullRect);
                sprites[style,part].name="Cenital "+style+" "+(Part)part;sprites[style,part].hideFlags=HideFlags.DontSave;
                Release(original[i]);Release(sources[i]);
            }
            atlas.Apply(false,true);
        }
        private static Sprite Draw(int style,Part part)
        {
            var infected=style>=4;var kind=(ZombieKind)Mathf.Max(0,style-4);
            var cloth=!infected?C(style==0?0x426F73u:style==1?0x8B5550u:style==2?0x617A51u:0x8C7A4Eu)
                :C(kind==ZombieKind.Runner?0x626568u:kind==ZombieKind.Toxic?0x959049u:kind==ZombieKind.Explosive?0xA4724Du:kind==ZombieKind.Boss?0x535852u:0x626D50u);
            var skin=infected?C(kind==ZombieKind.Toxic?0xA1AC79u:0xA2AD92u):C(style%2==0?0xBD9776u:0x9E7C60u);
            var vest=infected?Color.Lerp(cloth,Ink,0.25f):C(0x8B8064);var pants=C(0x46534E);
            var limb=part==Part.UpperArm||part==Part.Forearm||part==Part.Thigh||part==Part.Shin;
            var c=new IllustratedArt.Canvas(part==Part.Torso?128:part==Part.Pack?96:64,part==Part.Torso||limb||part==Part.Boot?112:64);
            switch(part)
            {
                case Part.Torso:
                    c.Polygon(P(11,83,24,100,46,104,82,104,104,100,117,83,105,23,94,10,34,10,23,23),Ink);
                    c.Polygon(P(15,82,27,97,46,100,82,100,101,97,113,82,101,25,92,15,36,15,27,25),cloth);
                    c.Polygon(P(31,83,45,92,83,92,97,83,93,28,35,28),vest);c.Box(61,28,3,56,Ink);
                    foreach(var x in new[]{38,70}){c.Panel(x,37,22,23,3,Color.Lerp(vest,Ink,0.12f));c.Box(x+3,55,16,2,Stitch);c.Panel(x,67,22,15,2,Color.Lerp(vest,Metal,0.12f));}
                    c.Round(29,17,70,10,3,C(0x3D443C));c.Panel(56,18,16,8,2,Metal);
                    c.Limb(24,87,43,94,3,Color.Lerp(cloth,Stitch,0.35f));c.Limb(85,94,104,87,3,Color.Lerp(cloth,Stitch,0.35f));
                    if(infected)
                    {
                        for(var i=0;i<5;i++)c.Limb(25+i*18,31+i%2*13,30+i*18,42+i%2*13,2,C(0x3D453B));
                        if(kind==ZombieKind.Toxic){c.Box(48,39,7,37,C(0xBDBA6C));c.Box(40,54,23,7,C(0xBDBA6C));}
                        if(kind==ZombieKind.Explosive)for(var x=43;x<91;x+=16)c.Panel(x,31,9,38,2,C(0x655A42));
                        if(kind==ZombieKind.Boss){c.Polygon(P(16,76,34,88,31,34,23,14),C(0x413F38));c.Polygon(P(112,76,94,88,97,34,105,14),C(0x413F38));}
                    }
                    break;
                case Part.Head:
                    c.Ellipse(11,31,4,8,Ink);c.Ellipse(53,31,4,8,Ink);c.Ellipse(11,32,3,6,skin);c.Ellipse(53,32,3,6,skin);
                    c.Ellipse(32,32,23,25,Ink);c.Ellipse(32,33,21,23,skin);c.Round(27,52,10,9,3,skin);
                    if(infected&&kind==ZombieKind.Toxic){c.Ellipse(32,31,22,24,cloth);c.Ellipse(32,36,16,19,C(0x3C4943));c.Round(23,51,18,8,3,C(0x65756A));}
                    else
                    {
                        var hair=infected?C(0x545B48):C(style%2==0?0x51473Cu:0x3F3C34u);c.Ellipse(32,29,19,21,hair);
                        for(var i=0;i<19;i++){var a=i*2.399f;var r=5+i%4*3;var x=32+Mathf.Cos(a)*r;var y=30+Mathf.Sin(a)*r;c.Limb(x,y,x+Mathf.Sin(a)*4,y+Mathf.Cos(a)*5,1.1f,Color.Lerp(hair,Stitch,0.18f));}
                        if(infected){c.Limb(38,17,44,34,2,skin);c.Limb(24,40,36,43,1.3f,C(0x7E7767));}
                    }
                    break;
                case Part.Boot:
                    c.Polygon(P(18,3,46,3,56,70,56,92,47,108,17,108,8,92,8,70),Ink);c.Polygon(P(21,7,43,7,52,71,52,91,45,104,19,104,12,91,12,71),C(0x5D5749));
                    c.Round(13,73,38,28,11,C(0x74705D));c.Round(21,14,22,32,5,C(0x42473E));for(var y=42;y<71;y+=9)c.Limb(20,y,44,y+2,1.4f,Stitch);c.Box(20,9,24,4,C(0xA09A7C));break;
                case Part.Hand:
                    c.Round(10,9,44,44,14,Ink);c.Round(13,12,38,38,12,infected?skin:C(0x50594C));
                    for(var x=17;x<49;x+=8){c.Round(x,37,6,20,3,infected?skin:C(0x727866));c.Box(x,44,5,2,Color.Lerp(skin,Ink,0.35f));}
                    c.Round(4,23,13,22,5,infected?skin:C(0x65705C));c.Box(18,13,28,5,Color.Lerp(skin,Ink,0.35f));break;
                case Part.Pack:
                    c.Panel(5,6,86,52,9,C(0x686B50));c.Panel(14,13,68,35,5,C(0x7B7B5B));c.Box(19,43,58,2,Stitch);foreach(var x in new[]{18,68})c.Panel(x,9,10,46,2,C(0x484E3E));break;
                case Part.Badge:
                    var patch=C(style==0?0x7CB4B4u:style==1?0xC0887Bu:style==2?0x92AC7Du:0xBEAC70u);c.Panel(10,19,44,26,4,Ink);c.Round(14,23,36,18,2,patch);c.Box(20,29,24,3,Stitch);break;
                default:
                    var arm=part==Part.UpperArm||part==Part.Forearm;var basis=arm?part==Part.Forearm&&infected?skin:cloth:pants;
                    c.Round(4,3,56,106,23,Ink);c.Round(7,6,50,100,21,basis);c.Round(10,12,8,86,4,Color.Lerp(basis,Metal,0.18f));c.Round(47,12,7,86,3,Color.Lerp(basis,Ink,0.22f));
                    c.Box(12,21,40,3,Color.Lerp(basis,Stitch,0.23f));if(part==Part.UpperArm||part==Part.Shin)c.Panel(13,40,38,37,8,Color.Lerp(basis,Ink,0.12f));
                    if(part==Part.Thigh){c.Panel(23,48,30,31,3,Color.Lerp(basis,Ink,0.08f));c.Box(27,74,22,2,Stitch);}if(part==Part.Forearm)c.Box(10,14,44,7,Color.Lerp(basis,Ink,0.3f));break;
            }
            c.Patina((uint)(style*37+(int)part*19));return c.Sprite("Cenital source "+style+" "+part,160,true);
        }
        private static Vector2[] P(params float[] v){var result=new Vector2[v.Length/2];for(var i=0;i<result.Length;i++)result[i]=new Vector2(v[i*2],v[i*2+1]);return result;}
        private static void Release(Object obj){if(Application.isPlaying)Object.Destroy(obj);else Object.DestroyImmediate(obj);}
    }
}
