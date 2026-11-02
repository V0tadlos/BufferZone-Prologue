using UnityEngine;
using AbstractCode;

namespace BufferZonePrologue
{
    public class CameraController : CameraContorllerAbstract
    {
        [Header("CameraController.")]

        [Header("Задержка до поиска игрока камерой.Должна быть больше задержки в PlayerSpawner.")]
        [SerializeField] private float m_Delay;

        private Timerok timer = new Timerok();

        [Header("Заспавнен ли игрок?")]
        private bool m_IsPlayerSpawn = false;

        /// <summary>
        /// Ищем плеера в старте.
        /// </summary>
        public new void Start()
        {
            base.Start();
        }

        public new void FixedUpdate()
        {
            base.FixedUpdate();
            if(m_IsPlayerSpawn == false)
            {
                m_Delay = timer.Timer(m_Delay);
                if (m_Delay == 0)
                {
                    var PlayerInputAction = FindAnyObjectByType<PlayerInputAction>();
                    if (PlayerInputAction != null)
                    {
                        m_PlayerPrefab = PlayerInputAction.gameObject;
                        m_IsPlayerSpawn = true;
                    }
                }
            }
        }
    }
}
