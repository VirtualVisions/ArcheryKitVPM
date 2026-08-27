using UnityEngine;

namespace Vowgan.ArcheryKit
{
    public class ArrowCheckpoint : ArrowTarget
    {

        [SerializeField] private Transform Point;
        
        
        protected override void OnHit(ArrowProp arrow)
        {
            base.OnHit(arrow);

            if (!localPlayer.IsOwner(arrow.gameObject)) return;
            localPlayer.TeleportTo(Point.position, localPlayer.GetRotation());
            arrow._Clear();
        }
    }
}