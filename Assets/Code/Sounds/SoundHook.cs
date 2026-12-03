using Unity.VisualScripting;
using UnityEngine;

namespace BufferZonePrologue
{
    public class SoundHook : MonoBehaviour
    {
        [Header("SoundHook.")]
        public SoundsEnum m_Sound;

        public void Play()
        {
            m_Sound.Play();
        }
    }
}
