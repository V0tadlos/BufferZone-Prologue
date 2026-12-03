using UnityEngine;

namespace AbstractCode
{
    /// <summary>
    /// Скрипт привязывает камеру к персонажу.
    /// </summary>
    public abstract class CameraContorllerAbstract : MonoBehaviour
    {
        [Header("CameraContorlAbstract.")]
        [Header("Префаб игрока.")]
        [SerializeField] protected GameObject m_PlayerPrefab;
        [Header("Смещение между камерой и пресонажем.")]
        [SerializeField] protected Vector3 m_Offset;
        private readonly Vector3 m_BasicOffset = new Vector3(2, 3, -16);
        private readonly Vector3 m_ZoomOffset = new Vector3(0, 2, -6);


        /// <summary>
        /// Расчитываем смещение на старте.
        /// </summary>
        protected void Start()
        {
            if (m_PlayerPrefab != null)
            {
                m_Offset = transform.position - m_PlayerPrefab.transform.position;
            }
        }

        /// <summary>
        /// Отправляем камеру за персонажем.
        /// </summary>
        protected void FixedUpdate()
        {
            if(m_PlayerPrefab != null)
            {
                transform.position = m_PlayerPrefab.transform.position + m_Offset;
            }
        }
    }
}
