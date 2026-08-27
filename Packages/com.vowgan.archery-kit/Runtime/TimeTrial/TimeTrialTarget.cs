
using UdonSharp;
using UnityEngine;

namespace Vowgan.ArcheryKit
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class TimeTrialTarget : ArrowTarget
    {
        
        public TimeTrial Controller;
        public Vector3 CurrentPosition;
        
        
        protected override void OnHit(ArrowProp arrow)
        {
            base.OnHit(arrow);
            if (localPlayer.IsOwner(Controller.gameObject))
            {
                // This is delayed by 2 frames to allow for the particle systems to play at the correct point.
                SendCustomEventDelayedFrames(nameof(_ReturnTarget), 2);
            }
        }

        public void _ReturnTarget()
        {
            Controller.HitTarget(this);
        }

        public void MoveTo(Vector3 pos)
        {
            if (CurrentPosition == pos) return;
            CurrentPosition = pos;
            transform.localPosition = pos;
            _Clear();
        }
        
    }
}