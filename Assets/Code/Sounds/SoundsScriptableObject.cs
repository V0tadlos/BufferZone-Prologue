using System;
using Unity.VisualScripting;
#if UNITY_EDITOR
using UnityEditor;
#endif

using UnityEngine;

namespace BufferZonePrologue
{
    [CreateAssetMenu()]
    public class SoundsScriptableObject : ScriptableObject
    {
        [SerializeField] private AudioClip[] m_Sounds = Array.Empty<AudioClip>();
        //Индексер, в квадратных скобках тип данных по которым мы индексируемся
        //Возвращает m_Sounds[(int)s]
        public AudioClip this[SoundsEnum s] => m_Sounds[(int)s];

#if UNITY_EDITOR
        [CustomEditor(typeof(SoundsScriptableObject))]
        public class SoundsInspector : Editor
        {
            private static readonly int soundCount = Enum.GetValues(typeof(SoundsEnum)).Length;
            private new SoundsScriptableObject target => base.target as SoundsScriptableObject;
            public override void OnInspectorGUI()
            {
                //Строка для сохранения аудиоклипов.
                EditorGUI.BeginChangeCheck();

                if (target.m_Sounds.Length < soundCount)
                {
                    //Array.Resize() - системная функция по изменению размеров массива
                    //где в качестве рефа даем изменяемый массив(ref target.m_Sounds)
                    //soundCount - новый размер
                    Array.Resize(ref target.m_Sounds, soundCount);
                }
                for (int i = 0; i < target.m_Sounds.Length; i++)
                {
                    target.m_Sounds[i] = EditorGUILayout.ObjectField(
                        $"{(SoundsEnum)i}: ", target.m_Sounds[i], typeof(AudioClip), false) as AudioClip;
                }

                if (EditorGUI.EndChangeCheck())
                {
                    EditorUtility.SetDirty(target);
                }
            }
        }
#endif
    }
}
