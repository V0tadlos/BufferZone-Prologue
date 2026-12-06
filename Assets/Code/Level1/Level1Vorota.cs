using UnityEngine;
using AbstractCode;
using UnityEngine.UI;

namespace BufferZonePrologue
{
    public class Level1Vorota : MonoBehaviour
    {
        [Header("Ворота трансформа.")]
        [SerializeField] private Transform m_VorotaTransform;
        [Header("Текст подсказки действия.")]
        [SerializeField] private Text m_PressEText;
        private PlayerInputAction m_PlayerInputAction;

        private SoundsEnum m_VorotaSound = SoundsEnum.ButtonClick;//TODO: добавить звук открывающихся ворот.



        private void Start()
        {
            m_PressEText.enabled = false;
        }

        protected void OnTriggerEnter(Collider collision)
        {
            var m_Player = collision.GetComponent<PlayerInputAction>();
            if (m_Player != null)
            {
                m_PressEText.enabled = true;
                m_PlayerInputAction = m_Player;
                m_PlayerInputAction.m_ActionVvod.AddListener(VorotaOpen);
            }
        }
        protected void OnTriggerExit(Collider collision)
        {
            var m_Player = collision.GetComponent<PlayerInputAction>();
            if (m_PlayerInputAction != null)
            {
                m_PressEText.enabled = false;
                m_PlayerInputAction.m_ActionVvod.RemoveListener(VorotaOpen);
                m_PlayerInputAction = null;
            }
        }

        private void VorotaOpen()
        {
            m_VorotaSound.Play();
            m_VorotaTransform.position = new Vector3(1, 4, -11.2f);
        }
    }
}
