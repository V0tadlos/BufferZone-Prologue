using UnityEngine;

namespace AbstractCode
{
    /// <summary>
    /// Скрипт упраляет триггерами на руках/ногах отвечающими за урон
    /// </summary>
    public abstract class HitBoxColliderAbstract : MonoBehaviour
    {
        [Header("HitBoxColliderAbstract.")]

        [Header("UnitAsset с настройками.")]
        [SerializeField] protected UnitAsset m_UnitAsset;

        [Header("GameObject, который наносит урон.")]
        [SerializeField] protected GameObject m_DamageObject;

        protected Collider m_Collider;
        protected int m_DamageAmount;

        public enum DamageType
        {
            DamageRightHand,
            DamageLeftHand,
            DamageLeg
        }

        [SerializeField] protected DamageType damageType;
        protected int m_CurrentDamage;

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
                    // Выключаем коллайдер после первого касания, чтобы не ударить дважды за взмах
                    SetHitBoxActive(false); 
                }
            }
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
            
            //m_DamageLeftHand = asset.damageLeftHand;
           //m_DamageLeg = asset.damageLeg;
        }
    }
}
