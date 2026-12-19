using System;
using UnityEngine;
namespace ZombieSurvival.Presentation
{
    public enum Cue { Shot, Reload, Step, Growl, Attack, Explosion, Purchase, Button, Victory, Defeat, Hurt, Heal, Spawn, Impact, Death }
    public enum ActorPose { Idle, Walk, Run, Aim, Fire, Reload, Hurt, Dead, Spawn, Dodge }
    [CreateAssetMenu(menuName = "Zombie Survival/Presentation Library")]
    public sealed class PresentationLibrary : ScriptableObject
    {
        public AudioClip menuMusic, combatMusic;
        public AudioClip[] sounds;
        public Sprite[] playerFrames, zombieFrames;
        public Sprite particle, glow;
        public Material material;
    }
    [Serializable] public sealed class VisualEvent
    {
        public int sequence;
        public Cue cue;
        public AudioFamily audioFamily;
        public Vector2 position, direction;
    }
}
