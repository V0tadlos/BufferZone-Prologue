using BufferZonePrologue;
using System.Collections;
using UnityEngine;

namespace AbstractCode
{
    /// <summary>
    /// Скрипт упраляет триггерами на руках/ногах отвечающими за урон
    /// </summary>
    public abstract class HitBoxColliderAbstract : MonoBehaviour
    {
        [Header("HitBoxColliderAbstract.")]

        [Tooltip("UnitAsset с настройками.")]
        [SerializeField] protected UnitAsset m_UnitAsset;

        [Tooltip("GameObject, который наносит урон.")]
        [SerializeField] protected GameObject m_DamageObject;

        protected Collider m_Collider;
        protected int m_DamageAmount;

        [Header("Звуки.")]
        private SoundsEnum m_HandHit = SoundsEnum.HandHit;
        private SoundsEnum m_LegHit = SoundsEnum.LegHit;

        public enum DamageType
        {
            DamageRightHand,
            DamageLeftHand,
            DamageLeg
        }

        [Tooltip("Выберите конечность с коллайдером.")]
        [SerializeField] protected DamageType damageType;
        protected int m_CurrentDamage;

        private Coroutine m_AttackCoroutine;

        [Header("Тайминги удара (в секундах)")]
        [Tooltip("Задержка перед включением коллайдера (время на замах)")]
        [SerializeField] protected float m_StartDelay = 0.2f;
        [Tooltip("Сколько секунд коллайдер будет активен во время удара")]
        [SerializeField] protected float m_ActiveDuration = 0.25f;

        private void Awake()
        {
            m_Collider = m_DamageObject.GetComponent<Collider>();
            m_Collider.enabled = false;
            GetParametersFromAsset(m_UnitAsset);
        }

        private void Update()
        {
            
        }

        protected void OnTriggerEnter(Collider collision)
        {
            // Игнорируем, если столкнулись с самим собой, своим родителем 
            // или любым объектом внутри нашей иерархии
            if (collision.transform.IsChildOf(this.transform) || this.transform.IsChildOf(collision.transform))
            {
                return;
            }

            if (collision.transform.root != this.transform.root)
            {
                var dest = collision.GetComponentInParent<DestructibleAbstract>();
                if(dest != null)
                {
                    dest.ApplyDamage(m_CurrentDamage);
                    print($"Damage = {m_CurrentDamage}");
                    // Выключаем коллайдер после первого касания, чтобы не ударить дважды за взмах
                    SetHitBoxActive(false);

                    if(damageType == DamageType.DamageLeftHand || damageType == DamageType.DamageRightHand)
                    {
                        m_HandHit.Play();
                    }
                    if(damageType == DamageType.DamageLeg)
                    {
                        m_LegHit.Play();
                    }
                }
            }
        }

        // ВЫЗЫВАЕМ ЭТОТ МЕТОД КОДОМ ПРИ СТАРТЕ АТАКИ
        public void StartAttackHitBox()
        {
            // Если предыдущий удар еще не закончился, сбрасываем таймер
            if (m_AttackCoroutine != null)
            {
                StopCoroutine(m_AttackCoroutine);
            }

            m_AttackCoroutine = StartCoroutine(HitBoxTimerRoutine());
        }

        // Метод для принудительной остановки (например, если персонажа ударили и сбили атаку)
        public void CancelAttackHitBox()
        {
            if (m_AttackCoroutine != null)
            {
                StopCoroutine(m_AttackCoroutine);
            }
            SetHitBoxActive(false);
        }

        private IEnumerator HitBoxTimerRoutine()
        {
            // 1. Ждем, пока персонаж делает замах
            yield return new WaitForSeconds(m_StartDelay);

            // 2. Включаем коллайдер на время самого удара
            SetHitBoxActive(true);
            yield return new WaitForSeconds(m_ActiveDuration);

            // 3. Выключаем коллайдер
            SetHitBoxActive(false);
        }

        // Метод управления коллайдером
        public void SetHitBoxActive(bool isActive)
        {
            if (m_Collider != null)
            {
                m_Collider.enabled = isActive;
            }
        }

        /// <summary>
        /// Берем параметры из asseta
        /// </summary>
        /// <param name="asset">asset персонажа, на котором весит скрипт.</param>
        protected void GetParametersFromAsset(UnitAsset asset)
        {
            switch(damageType)
            {
                case DamageType.DamageRightHand:
                    m_CurrentDamage = asset.damageRightHand;
                    break;
                case DamageType.DamageLeftHand:
                    m_CurrentDamage = asset.damageLeftHand;
                    break;
                case DamageType .DamageLeg:
                    m_CurrentDamage = asset.damageLeg;
                    break;
                default: m_CurrentDamage = 0;
                    break;
            }
        }
    }
}
