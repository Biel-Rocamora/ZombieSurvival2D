using L = ZombieSurvival.UI.GameLanguage;
using System;
using System.Collections.Generic;
using UnityEngine;
namespace ZombieSurvival.UI
{
    public static class NeonUI
    {
        public static readonly Color Ink = new Color(.035f,.045f,.085f), Cyan = new Color(.48f,.96f,.77f), Pink = new Color(1,.49f,.42f), Lavender = new Color(.70f,.65f,1), Gold = new Color(1,.78f,.47f);
        private static GUISkin skin;
        private static Texture2D round, glow, backdrop;
        private static GUIStyle cardTitle, cardDetail, hero, tag;
        private static readonly Dictionary<string,float> motions = new Dictionary<string,float>();
        public static GUIStyle Title { get; private set; }
        public static GUIStyle Subtitle { get; private set; }
        public static GUIStyle Muted { get; private set; }
        public static GUIStyle Small { get; private set; }
        public static GUIStyle RectButtonStyle { get; private set; }
        public static bool ReducedMotion => SettingsUI.Data?.reducedEffects == true;
        // Antialiased rounded surfaces are cached once and stretched with nine-slice borders.
        private static Texture2D Shape(int size,float radius,Color top,Color bottom)
        {
            var texture = new Texture2D(size,size,TextureFormat.RGBA32,false) { name="UI rounded surface",hideFlags=HideFlags.HideAndDontSave,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear };
            var pixels = new Color[size*size];
            for(var y=0;y<size;y++) for(var x=0;x<size;x++)
            {
                var q=new Vector2(Mathf.Abs(x+.5f-size/2f),Mathf.Abs(y+.5f-size/2f))-Vector2.one*(size/2f-radius-1);
                var d=new Vector2(Mathf.Max(q.x,0),Mathf.Max(q.y,0)).magnitude+Mathf.Min(Mathf.Max(q.x,q.y),0)-radius;
                var color=Color.Lerp(bottom,top,y/(float)(size-1)); color.a*=Mathf.Clamp01(.5f-d); pixels[y*size+x]=color;
            }
            texture.SetPixels(pixels); texture.Apply(false,true); return texture;
        }
        private static void Setup()
        {
            round=Shape(96,24,Color.white,Color.white);
            glow=new Texture2D(128,128,TextureFormat.RGBA32,false) { name="UI soft light",hideFlags=HideFlags.HideAndDontSave,wrapMode=TextureWrapMode.Clamp };
            var pixels=new Color[128*128];
            for(var y=0;y<128;y++) for(var x=0;x<128;x++) { var d=new Vector2((x-63.5f)/63.5f,(y-63.5f)/63.5f).magnitude; pixels[y*128+x]=new Color(1,1,1,Mathf.Pow(Mathf.Max(0,1-d),2)); }
            glow.SetPixels(pixels); glow.Apply(false,true);
            backdrop=new Texture2D(2,128,TextureFormat.RGBA32,false) { name="UI night gradient",hideFlags=HideFlags.HideAndDontSave,wrapMode=TextureWrapMode.Clamp };
            var colors=new Color[256]; for(var y=0;y<128;y++) for(var x=0;x<2;x++) colors[y*2+x]=Color.Lerp(new Color(.075f,.10f,.17f),Ink,y/127f);
            backdrop.SetPixels(colors); backdrop.Apply(false,true);
            skin=UnityEngine.Object.Instantiate(GUI.skin); skin.hideFlags=HideFlags.HideAndDontSave; skin.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var white=new Color(.94f,.96f,1);
            foreach(var s in new[]{skin.label,skin.button,skin.textField,skin.toggle,skin.box}) { s.fontSize=17;s.normal.textColor=white;s.wordWrap=true; }
            skin.label.padding=new RectOffset(4,4,4,4); skin.label.richText=false;
            skin.button.border=new RectOffset(14,14,14,14); skin.button.padding=new RectOffset(18,18,4,4);
            skin.button.normal.background=Shape(64,14,new Color(.15f,.21f,.30f),new Color(.15f,.21f,.30f));
            skin.button.hover.background=Shape(64,14,new Color(.22f,.33f,.38f),new Color(.22f,.33f,.38f));
            skin.button.active.background=Shape(64,14,new Color(.28f,.44f,.42f),new Color(.28f,.44f,.42f));
            skin.button.onNormal.background=Shape(64,14,new Color(.20f,.37f,.36f),new Color(.20f,.37f,.36f));
            skin.button.onHover.background=skin.button.hover.background; skin.button.onActive.background=skin.button.active.background;
            skin.button.normal.textColor=white; skin.button.hover.textColor=Cyan; skin.button.active.textColor=Color.white; skin.button.onNormal.textColor=Cyan;
            skin.button.onHover.textColor=skin.button.onActive.textColor=Color.white; skin.button.fontStyle=FontStyle.Bold; skin.button.margin=new RectOffset(5,5,5,5);
            skin.box.normal.background=Shape(96,24,new Color(.10f,.14f,.22f,.98f),new Color(.065f,.09f,.16f,.98f));
            skin.box.border=new RectOffset(24,24,24,24); skin.box.padding=new RectOffset(24,24,20,20);
            skin.textField.border=new RectOffset(12,12,12,12); skin.textField.padding=new RectOffset(14,14,8,8);
            skin.textField.normal.background=Shape(48,12,new Color(.055f,.08f,.14f),new Color(.055f,.08f,.14f));
            skin.textField.focused.background=Shape(48,12,new Color(.13f,.23f,.28f),new Color(.09f,.15f,.22f)); skin.textField.focused.textColor=white;
            skin.toggle.normal.background=Shape(28,14,new Color(.22f,.28f,.38f),new Color(.14f,.19f,.29f)); skin.toggle.onNormal.background=Shape(28,14,Cyan,new Color(.20f,.69f,.58f));
            skin.toggle.hover.background=skin.toggle.active.background=skin.toggle.normal.background; skin.toggle.onHover.background=skin.toggle.onActive.background=skin.toggle.onNormal.background;
            skin.toggle.border=new RectOffset(14,14,14,14); skin.toggle.padding=new RectOffset(37,4,5,0);
            skin.horizontalSlider.normal.background=Shape(32,16,new Color(.22f,.28f,.38f),new Color(.22f,.28f,.38f));
            skin.horizontalSlider.border=new RectOffset(14,14,5,5);skin.horizontalSlider.fixedHeight=10;skin.horizontalSlider.margin=new RectOffset(8,8,10,10);
            skin.horizontalSliderThumb.normal.background=Shape(32,16,Cyan,Cyan);skin.horizontalSliderThumb.hover.background=skin.horizontalSliderThumb.active.background=skin.horizontalSliderThumb.normal.background;
            skin.horizontalSliderThumb.fixedWidth=23;skin.horizontalSliderThumb.fixedHeight=10;skin.horizontalSliderThumb.overflow=new RectOffset(0,0,6,7);
            skin.verticalScrollbar.normal.background=null;skin.verticalScrollbar.fixedWidth=9;
            skin.verticalScrollbarThumb.normal.background=Shape(32,16,new Color(.34f,.43f,.57f),new Color(.34f,.43f,.57f));
            skin.verticalScrollbarThumb.hover.background=skin.verticalScrollbarThumb.active.background=skin.verticalScrollbarThumb.normal.background;skin.verticalScrollbarThumb.border=new RectOffset(4,4,12,12);
            skin.scrollView.normal.background=null;
            Title=new GUIStyle(skin.label){fontSize=36,fontStyle=FontStyle.Bold};Title.normal.textColor=white;
            Subtitle=new GUIStyle(skin.label){fontSize=20,fontStyle=FontStyle.Bold};Subtitle.normal.textColor=Cyan;
            Muted=new GUIStyle(skin.label){fontSize=14};Muted.normal.textColor=new Color(.67f,.73f,.83f);
            Small=new GUIStyle(skin.label){fontSize=13,padding=new RectOffset(0,0,0,0)};
            hero=new GUIStyle(Title){padding=new RectOffset(0,0,0,0)};cardTitle=new GUIStyle(Title){padding=new RectOffset(0,0,0,0)};
            cardDetail=new GUIStyle(Muted){padding=new RectOffset(0,0,0,0)};tag=new GUIStyle(Small){alignment=TextAnchor.MiddleCenter,padding=new RectOffset(4,4,0,0)};
            RectButtonStyle=new GUIStyle(skin.button){fixedHeight=0};
        }
        public static IDisposable Use()
        {
            var old=GUI.skin;if(skin==null||round==null)Setup();var compact=Screen.height<600;var scale=SettingsUI.Data?.interfaceScale??1;
            skin.button.fontSize=skin.label.fontSize=skin.textField.fontSize=skin.toggle.fontSize=Mathf.RoundToInt((compact?14:17)*scale);
            skin.button.fixedHeight=(compact?30:44)*scale;skin.toggle.fixedHeight=34*scale;skin.textField.fixedHeight=40*scale;
            RectButtonStyle.fontSize=skin.button.fontSize;
            skin.button.margin.top=skin.button.margin.bottom=compact?3:5;
            Title.fontSize=Mathf.RoundToInt((compact?26:36)*Mathf.Min(scale,1.25f));Subtitle.fontSize=Mathf.RoundToInt((compact?17:20)*scale);
            Small.fontSize=Mathf.RoundToInt(13*scale);Muted.fontSize=Mathf.RoundToInt(14*scale);tag.fontSize=Small.fontSize;
            Muted.normal.textColor=SettingsUI.Data?.highContrast==true?Color.white:new Color(.67f,.73f,.83f);Subtitle.normal.textColor=SettingsUI.Data?.highContrast==true?Color.white:Cyan;
            GUI.skin=skin;return new Restore(()=>GUI.skin=old);
        }
        private sealed class Restore:IDisposable { private readonly Action action;public Restore(Action value)=>action=value;public void Dispose()=>action(); }
        public static IDisposable Enter(float started)
        {
            var matrix=GUI.matrix;var color=GUI.color;var t=ReducedMotion?1:Mathf.SmoothStep(0,1,(Time.unscaledTime-started)/.24f);
            GUI.matrix=matrix*Matrix4x4.Translate(new Vector3(0,(1-t)*14,0));GUI.color=new Color(color.r,color.g,color.b,color.a*t);
            return new Restore(()=>{GUI.matrix=matrix;GUI.color=color;});
        }
        public static bool Button(string label,params GUILayoutOption[] options){var clicked=MenuNavigation.Button(label,options);if(clicked)ClickSound();return clicked;}
        public static bool Button(Rect rect,string label){var clicked=MenuNavigation.Button(rect,label);if(clicked)ClickSound();return clicked;}
        public static bool Toggle(bool value,string label)
        {
            var scale=SettingsUI.Data?.interfaceScale??1;
            var rect=GUILayoutUtility.GetRect(new GUIContent("        "+label),GUI.skin.label,GUILayout.MinHeight(34*scale),GUILayout.ExpandWidth(true));
            var track=new Rect(rect.x+4,rect.center.y-11,42,22);Rounded(track,value?Cyan:new Color(.24f,.30f,.40f),11);
            Rounded(new Rect(track.x+(value?23:3),track.y+3,16,16),value?Ink:Color.white,8);
            GUI.Label(new Rect(rect.x+56,rect.y,rect.width-56,rect.height),label);
            if(GUI.Button(rect,"",GUIStyle.none)){ClickSound();return !value;}return value;
        }
        private static void ClickSound(){var system=Presentation.PresentationSystem.For(UnityEngine.SceneManagement.SceneManager.GetActiveScene());if(system!=null)system.Play(new Presentation.VisualEvent{cue=Presentation.Cue.Button});}
        public static void Fill(Rect area,Color color){var old=GUI.color;GUI.color*=color;GUI.DrawTexture(area,Texture2D.whiteTexture);GUI.color=old;}
        public static void Rounded(Rect rect,Color color,float radius=20)
        {if(round==null)Setup();GUI.DrawTexture(rect,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color*GUI.color,0,radius);}
        public static void Tag(Rect rect,string text,Color accent)
        {
            Rounded(rect,new Color(accent.r,accent.g,accent.b,.14f),rect.height/2);
            var old=tag.normal.textColor;var size=tag.fontSize;tag.wordWrap=false;
            var required=tag.CalcSize(new GUIContent(text)).x;
            if(required>rect.width-12)tag.fontSize=Mathf.Max(10,Mathf.FloorToInt(size*(rect.width-12)/required));
            tag.normal.textColor=SettingsUI.Data?.highContrast==true?Color.white:accent;GUI.Label(rect,text,tag);tag.normal.textColor=old;tag.fontSize=size;
        }
        private static void Light(Rect rect,Color color){var old=GUI.color;GUI.color*=color;GUI.DrawTexture(rect,glow);GUI.color=old;}
        public static void Background(float time)
        {
            if(backdrop==null)Setup();if(ReducedMotion)time=0;GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),backdrop);
            var size=Mathf.Max(Screen.width,Screen.height)*.95f;
            Light(new Rect(-size*.34f+Mathf.Sin(time*.12f)*25,-size*.30f,size,size),new Color(.27f,.72f,.63f,.40f));
            Light(new Rect(Screen.width-size*.65f,Screen.height-size*.65f+Mathf.Cos(time*.1f)*22,size,size),new Color(.61f,.45f,.94f,.46f));
            Light(new Rect(Screen.width*.45f,-size*.45f,size*.8f,size*.8f),new Color(1,.43f,.34f,.18f));
            for(var i=0;i<18;i++){var x=(.08f+(i*73%89)/100f)*Screen.width;var y=Mathf.Repeat(i*83+time*(2+i%3),Screen.height+30)-15;var d=i%3==0?5:3;Rounded(new Rect(x,y,d,d),new Color(.73f,.85f,.92f,.18f),3);}
        }
        public static bool ModeCard(Rect rect,string title,string detail,string badge,Color accent,int icon)
        {
            var focus=MenuNavigation.NextFocused;var over=GUI.enabled&&(focus||rect.Contains(Event.current.mousePosition));motions.TryGetValue(title,out var motion);
            if(Event.current.type==EventType.Repaint){motion=ReducedMotion?(over?1:0):Mathf.MoveTowards(motion,over?1:0,Time.unscaledDeltaTime*7);if(motions.Count>64)motions.Clear();motions[title]=motion;}
            var r=rect;r.y-=motion*3;Rounded(new Rect(r.x,r.y+7,r.width,r.height),new Color(0,0,0,.16f),24);
            Rounded(r,Color.Lerp(new Color(accent.r*.16f+.065f,accent.g*.16f+.065f,accent.b*.16f+.065f),new Color(accent.r*.25f+.10f,accent.g*.25f+.10f,accent.b*.25f+.10f),motion),24);
            if(focus||SettingsUI.Data?.highContrast==true)Rounded(new Rect(r.x+14,r.yMax-4,r.width-28,3),accent,2);
            var compact=r.height<125;var pad=compact?15:22;var diameter=compact?31:44;var symbol=new Rect(r.x+pad,r.y+pad,diameter,diameter);
            Rounded(symbol,new Color(accent.r,accent.g,accent.b,.18f),diameter/2f);Icon(symbol,accent,icon);
            var factor=Mathf.Min(SettingsUI.Data?.interfaceScale??1,1.35f);cardTitle.fontSize=Mathf.RoundToInt((compact?16:21)*factor);cardTitle.normal.textColor=Color.white;
            var textX=compact?symbol.xMax+11:r.x+pad;var textY=compact?r.y+pad:symbol.yMax+15;
            GUI.Label(new Rect(textX,textY,r.xMax-textX-pad,compact?42:52),title,cardTitle);
            if(compact&&r.height>=90){cardDetail.fontSize=Mathf.RoundToInt(12*factor);cardDetail.normal.textColor=SettingsUI.Data?.highContrast==true?Color.white:new Color(.73f,.79f,.87f);GUI.Label(new Rect(r.x+pad,r.y+pad+45,r.width-pad*2,r.height-pad-47),detail,cardDetail);}
            if(!compact){cardDetail.fontSize=Mathf.RoundToInt(14*factor);cardDetail.normal.textColor=SettingsUI.Data?.highContrast==true?Color.white:new Color(.73f,.79f,.87f);GUI.Label(new Rect(r.x+pad,r.yMax-64,r.width-pad*2,49),detail,cardDetail);Tag(new Rect(r.xMax-88,r.y+pad+5,66,27),badge,accent);}
            var clicked=MenuNavigation.Button(rect,"",GUIStyle.none);if(clicked)ClickSound();return clicked;
        }
        private static void Icon(Rect r,Color color,int kind)
        {
            var c=r.center;var d=r.width;
            if(kind==3){Rounded(new Rect(c.x-3,c.y-d*.24f,6,d*.48f),color,3);Rounded(new Rect(c.x-d*.24f,c.y-3,d*.48f,6),color,3);}
            else if(kind==2){Rounded(new Rect(c.x-d*.25f,c.y-8,d*.21f,16),color,4);Rounded(new Rect(c.x+2,c.y-8,d*.21f,16),color,4);}
            else{Rounded(new Rect(c.x-4,c.y-4,8,8),color,4);for(var i=0;i<3;i++){var a=i*Mathf.PI*2/3-Mathf.PI/2;var p=c+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*d*.29f;Rounded(new Rect(p.x-3,p.y-3,6,6),color,3);}}
        }
        public static void HomeHero(Rect r,bool compact)
        {
            hero.fontSize=compact?31:Mathf.Clamp(Mathf.RoundToInt(r.width*.18f),38,76);hero.normal.textColor=Color.white;
            if(compact){GUI.Label(r,"ZOMBIE SURVIVAL",hero);return;}
            Tag(new Rect(r.x,r.y,Mathf.Min(270,r.width),30),L.Text("PvP + ZOMBIS / SUPERVIVENCIA"),Cyan);
            GUI.Label(new Rect(r.x,r.y+60,r.width+12,100),"ZOMBIE",hero);hero.normal.textColor=Pink;
            GUI.Label(new Rect(r.x,r.y+60+hero.fontSize,r.width+12,110),"SURVIVAL",hero);
            GUI.Label(new Rect(r.x+3,r.y+95+hero.fontSize*2,r.width-16,95),L.Text("Tres mundos en ruinas.\nUna oportunidad para sobrevivir."),Muted);
            Tag(new Rect(r.x,r.y+95+hero.fontSize*2+Muted.fontSize*2.7f+16,220,31),L.Text("ELIGE COMO JUGAR  >"),Gold);
        }
    }
}
