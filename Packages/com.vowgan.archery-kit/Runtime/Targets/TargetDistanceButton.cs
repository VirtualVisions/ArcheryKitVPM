using UnityEngine;

namespace Vowgan.ArcheryKit
{
    [RequireComponent(typeof(MeshRenderer))]
    public class TargetDistanceButton : ArrowTargetBase
    {

        public float Distance = 5;
        public TargetDistanceSetter DistanceSetter;
        public Material SignOff;
        public Material SignOn;

        private MeshRenderer displayRenderer;
        
        
        protected override void Init()
        {
            base.Init();
            displayRenderer = GetComponent<MeshRenderer>();
        }

        protected override void OnHit(ArrowProp arrow)
        {
            base.OnHit(arrow);
            
            if (!localPlayer.IsOwner(arrow.gameObject)) return;
            DistanceSetter._SetDistance(this);
        }

        public void DisplaySign(bool value)
        {
            displayRenderer.sharedMaterial = value ? SignOn : SignOff;
        }
        
    }
}