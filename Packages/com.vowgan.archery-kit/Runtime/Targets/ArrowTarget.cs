using UdonSharp;
using UnityEngine;

namespace Vowgan.ArcheryKit
{
    
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class ArrowTarget : ArrowTargetBase
    {

        public ParticleSystem ParticleSystem;
        public AudioClip Clip;
        public float SoundRange = 50;
        
        
        protected override void OnHit(ArrowProp arrow)
        {
            base.OnHit(arrow);
            ParticleSystem.Play();
            AudioPlayer._PlaySound(Clip, transform.position, SoundRange);
        }
    }
}