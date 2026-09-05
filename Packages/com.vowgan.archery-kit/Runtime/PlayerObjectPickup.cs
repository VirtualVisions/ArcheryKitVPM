using UdonSharp;
using UnityEngine;
using VRC.SDK3.Components;
using VRC.SDKBase;

namespace Vowgan.ArcheryKit
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    [RequireComponent(typeof(VRCPlayerObject))]
    public class PlayerObjectPickup : UdonSharpBehaviour
    {

        [SerializeField] private VRCPickup[] _pickup;
        
        private void Start()
        {
            bool isOwner = Networking.IsOwner(gameObject);
            foreach (VRCPickup pickup in _pickup)
            {
                pickup.pickupable = isOwner;
            }
        }
    }
}