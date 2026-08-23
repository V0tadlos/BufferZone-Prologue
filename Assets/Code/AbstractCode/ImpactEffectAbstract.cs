using UnityEngine;

namespace AbstractCode
{
    /// <summary>
    /// Код для создания и удаления еффектов, префабов и тд.
    /// </summary>
    public class ImpactEffectAbstract : MonoBehaviour
    {
        [Header("ImpactEffectAbstract.")]
        [Header("Время жизни обьекта.")]
        [SerializeField] private float m_Lifetime;

        [Header("Таймер.")]
        private TimerAbstract m_Timer = new TimerAbstract();

        private void Update()
        {
            m_Lifetime = m_Timer.Timer(m_Lifetime);
            if (m_Lifetime == 0)
            {
                Destroy(gameObject);
            }
        }
    }
}

