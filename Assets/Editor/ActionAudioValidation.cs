using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using ZombieSurvival.Presentation;
namespace ZombieSurvival.Editor
{
    public static class ActionAudioValidation
    {
        [MenuItem("Tools/Zombie Survival/Validate Action Audio")]
        public static void Validate()
        {
            var report=new System.Text.StringBuilder(DateTimeOffset.Now.ToString("O")+"\n");
            var preview=new List<float>();const int rate=44100;
            foreach(var folder in new[]{"Pistol","Automatic","Shotgun","Rifle","Step","Impact","Flesh"})
            {
                var bank=Resources.LoadAll<AudioClip>("ActionAudio/"+folder);
                if(bank.Length!=(folder=="Step"||folder=="Impact"||folder=="Flesh"?5:3))throw new Exception("Missing audio variants: "+folder);
                Array.Sort(bank,(a,b)=>string.CompareOrdinal(a.name,b.name));
                foreach(var clip in bank)
                {
                    clip.LoadAudioData();var data=new float[clip.samples*clip.channels];
                    if(!clip.GetData(data,0))throw new Exception("Cannot read imported audio: "+clip.name);
                    var peak=0f;foreach(var sample in data){if(float.IsNaN(sample))throw new Exception("Invalid sample");peak=Mathf.Max(peak,Mathf.Abs(sample));}
                    if(peak<0.01f||clip.length<0.01f||clip.length>5)throw new Exception("Silent or unsuitable clip: "+clip.name);
                    report.AppendLine(folder+"/"+clip.name+": "+clip.length.ToString("F3")+"s peak "+peak.ToString("F3"));
                }
                // Audible review: a representative shot of each weapon, five concrete steps, and two impacts.
                var count=folder=="Step"?5:1;
                for(var n=0;n<count;n++)
                {
                    var clip=bank[n];var data=new float[clip.samples*clip.channels];clip.GetData(data,0);
                    var length=Mathf.CeilToInt(clip.length*rate);var gain=folder=="Step"?0.35f:0.65f;
                    for(var i=0;i<length;i++)
                    {
                        var frame=Mathf.Min(clip.samples-1,(int)(i*(double)clip.frequency/rate));var value=0f;
                        for(var ch=0;ch<clip.channels;ch++)value+=data[frame*clip.channels+ch]/clip.channels;
                        preview.Add(Mathf.Clamp(value*gain,-0.98f,0.98f));
                    }
                    for(var i=0;i<(folder=="Step"?0.18f:0.4f)*rate;i++)preview.Add(0);
                }
            }
            foreach(var family in new[]{AudioFamily.Pistol,AudioFamily.Automatic,AudioFamily.Shotgun,AudioFamily.Rifle})
            {
                var a=ActionAudio.Pick(Cue.Shot,family);var b=ActionAudio.Pick(Cue.Shot,family);
                if(a==null||a==b)throw new Exception("Shot variant rotation failed");
            }
            if(ActionAudio.Pick(Cue.Impact,AudioFamily.Flesh)==ActionAudio.Pick(Cue.Impact,AudioFamily.Default))throw new Exception("Body and stone impacts must differ");
            var message=new VisualEvent{cue=Cue.Shot,audioFamily=AudioFamily.Shotgun};
            if(JsonUtility.FromJson<VisualEvent>(JsonUtility.ToJson(message)).audioFamily!=AudioFamily.Shotgun)throw new Exception("Audio family not serialized");
            var path="Documentation/Audio-Preview.wav";
            using(var writer=new BinaryWriter(File.Create(path)))
            {
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));writer.Write(36+preview.Count*2);writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16);writer.Write((short)1);writer.Write((short)1);writer.Write(rate);writer.Write(rate*2);writer.Write((short)2);writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));writer.Write(preview.Count*2);foreach(var sample in preview)writer.Write((short)(sample*32767));
            }
            report.AppendLine("PASS: 27 non-silent clips; four shot families; five concrete steps; five stone and five body impacts; variants rotate; network JSON preserves audio family.");
            File.WriteAllText("Documentation/ACTION_AUDIO_RESULTS.txt",report.ToString());Debug.Log("ACTION AUDIO PASSED\n"+report);
        }
    }
}
