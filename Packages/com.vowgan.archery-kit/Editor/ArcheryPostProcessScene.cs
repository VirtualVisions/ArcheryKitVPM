using UdonSharpEditor;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using Vowgan.Contact;
using VRC.Udon;

namespace Vowgan.ArcheryKit.Editor
{
    public static class ArcheryPostProcessScene
    {
        // This runs before Contact's PPS callback.
        [PostProcessScene(-101)]
        public static void PostProcessScene()
        {
            ArrowPool[] pools = Object.FindObjectsByType<ArrowPool>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            
            //TODO: At present, this instantiation process bricks any scripts instantiated this way as a child to a
            // PlayerObject component. Until that is resolved, the "Fill Arrow Pool" button on the ArrowPool component
            // should be used for populating arrows.
            /*
            foreach (ArrowPool pool in pools)
            {
                List<ArrowProp> arrows = new();
                for (int i = 0; i < pool.ArrowCount; i++)
                {
                    ArrowProp arrow = Instantiate(pool.ArrowPrefab, pool.transform);
                    arrow.transform.localPosition = Vector3.zero;
                    arrow.name = $"Arrow {i}";
                    arrow.Pool = pool;
                    arrows.Add(arrow);
                }
                
                pool.Arrows = arrows.ToArray();
            }
            */
            
            ContactAudioPlayer audioPlayer = Object.FindObjectOfType<ContactAudioPlayer>();
            if (!audioPlayer) // If there's no audio player, but we need one...
            {
                if (pools.Length != 0)
                {
                    GameObject contactObj = new GameObject("Contact Audio Player");
                    audioPlayer = contactObj.AddUdonSharpComponent<ContactAudioPlayer>();

                    if (EditorApplication.isPlaying)
                    {
                        UdonBehaviour udonProxy = UdonSharpEditorUtility.GetBackingUdonBehaviour(audioPlayer);
                        UdonManager.Instance.RegisterUdonBehaviour(udonProxy);
                    }
                }
            }

            ArrowTargetBase[] targetBases = Object.FindObjectsByType<ArrowTargetBase>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (ArrowTargetBase target in targetBases) target.AudioPlayer = audioPlayer;
            
            ArrowProp[] arrowProps = Object.FindObjectsByType<ArrowProp>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (ArrowProp arrow in arrowProps) arrow.AudioPlayer = audioPlayer;

            TimeTrial[] timeTrials = Object.FindObjectsByType<TimeTrial>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (TimeTrial trial in timeTrials) trial.AudioPlayer = audioPlayer;
            
        }
        
    }
}