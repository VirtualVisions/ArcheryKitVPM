using System.Collections.Generic;
using UdonSharpEditor;
using UnityEditor;
using UnityEngine;

namespace Vowgan.ArcheryKit.Editor
{
    [CustomEditor(typeof(ArrowPool))]
    public class ArrowPoolEditor : UnityEditor.Editor
    {

        private ArrowPool _script;
        
        private void OnEnable()
        {
            _script = (ArrowPool)target;
        }

        public override void OnInspectorGUI()
        {
            if (UdonSharpGUI.DrawDefaultUdonSharpBehaviourHeader(target)) return;
            base.OnInspectorGUI();
            if (GUILayout.Button("Fill Arrow Pool"))
            {
                Undo.RecordObject(_script, "Filled arrow pool.");

                List<ArrowProp> arrows = new List<ArrowProp>();
                
                foreach (ArrowProp arrow in _script.Arrows)
                {
                    if (arrow) Undo.DestroyObjectImmediate(arrow.gameObject);
                }

                bool arrowIsPrefab = PrefabUtility.IsPartOfAnyPrefab(_script.ArrowPrefab);
                
                for (int i = 0; i < _script.ArrowCount; i++)
                {
                    ArrowProp arrow = arrowIsPrefab ? 
                        (ArrowProp)PrefabUtility.InstantiatePrefab(_script.ArrowPrefab, _script.transform) :
                        Instantiate(_script.ArrowPrefab, _script.transform);
                    
                    Undo.RegisterCreatedObjectUndo(arrow, $"Instantiated arrow {i}");
                    arrow.transform.localPosition = Vector3.zero;
                    arrow.gameObject.name = $"Arrow {i}";
                    arrow.Pool = _script;
                    arrows.Add(arrow);
                }

                _script.Arrows = arrows.ToArray();
            }
        }
    }
}