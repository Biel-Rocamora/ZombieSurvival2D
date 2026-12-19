using System;
using System.Collections.Generic;
using UnityEngine;
using ZombieSurvival.Weapons;
namespace ZombieSurvival.Presentation
{
    public enum AudioFamily { Default, Pistol, Automatic, Shotgun, Rifle, Flesh }
    public static class ActionAudio
    {
        private static readonly Dictionary<string,AudioClip[]> clips=new Dictionary<string,AudioClip[]>();
        private static readonly Dictionary<string,int> cursors=new Dictionary<string,int>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset(){clips.Clear();cursors.Clear();}
        public static AudioFamily Weapon(WeaponData weapon)
        {
            if(weapon==null)return AudioFamily.Pistol;
            if(weapon.pellets>1)return AudioFamily.Shotgun;
            if(weapon.automatic)return AudioFamily.Automatic;
            return weapon.slot==WeaponSlot.Primary?AudioFamily.Rifle:AudioFamily.Pistol;
        }
        public static string Folder(Cue cue,AudioFamily family)
        {
            if(cue==Cue.Step)return "Step";
            if(cue==Cue.Impact)return family==AudioFamily.Flesh?"Flesh":"Impact";
            if(cue==Cue.Shot)return family==AudioFamily.Automatic?"Automatic":family==AudioFamily.Shotgun?"Shotgun":family==AudioFamily.Rifle?"Rifle":"Pistol";
            return null;
        }
        public static AudioClip Pick(Cue cue,AudioFamily family)
        {
            var folder=Folder(cue,family);if(folder==null)return null;
            if(!clips.TryGetValue(folder,out var bank))
            {
                bank=Resources.LoadAll<AudioClip>("ActionAudio/"+folder);
                Array.Sort(bank,(a,b)=>string.CompareOrdinal(a.name,b.name));clips[folder]=bank;
            }
            if(bank.Length==0)return null;
            cursors.TryGetValue(folder,out var index);cursors[folder]=(index+1)%bank.Length;
            return bank[index];
        }
    }
}
