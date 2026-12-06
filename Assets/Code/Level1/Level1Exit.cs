using UnityEngine;
using AbstractCode;

namespace BufferZonePrologue
{
    public class Level1Exit : MonoBehaviour
    {
        private ScenesLoader m_SceneLoader;
        private void Awake()
        {
            m_SceneLoader = ScenesLoader.Instance;
        }
        protected void OnTriggerEnter(Collider collision)
        {
            var m_Player = collision.GetComponent<PlayerInputAction>();
            if(m_Player != null)
            {
                m_SceneLoader.StartLevel2();
            }
        }
    }
}
