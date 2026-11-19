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

<<<<<<< HEAD
=======
<<<<<<< HEAD
<<<<<<< HEAD
>>>>>>> bb1fcb66a86ade160be6543f0be5a1f156d65fee
        public enum DamageType
        {
            DamageRightHand,
            DamageLeftHand,
            DamageLeg
        }
<<<<<<< HEAD

        [SerializeField] protected DamageType damageType;
        protected int m_CurrentDamage;

        private void Awake()
        {
            m_Collider = m_DamageObject.GetComponent<Collider>();
=======

        [SerializeField] protected DamageType damageType;
        protected int m_CurrentDamage;

        private void Awake()
        {
            m_Collider = m_DamageObject.GetComponent<Collider>();
=======
=======
>>>>>>> bcf5f6c8e0a86ded4c21f2d588a649e7335002b2
        [SerializeField] protected GameObject m_RightHand;
        protected Collider m_ColliderRightHand;
        protected int m_DamageRightHand;

        [Header("Коллайдер левой руки.")]

        [SerializeField] protected GameObject m_LeftHand;
        protected Collider m_ColliderLeftHand;
        protected int m_DamageLeftHand;

        [Header("Коллайдер ноги.")]

        [SerializeField] protected GameObject m_Leg;
        protected Collider m_ColliderLeg;
        protected int m_DamageLeg;

        private void Awake()
        {
            m_ColliderRightHand = m_RightHand.GetComponent<Collider>();
            m_ColliderLeftHand = m_LeftHand.GetComponent<Collider>();
            m_ColliderLeg = m_Leg.GetComponent<Collider>();
<<<<<<< HEAD
>>>>>>> bcf5f6c8e0a86ded4c21f2d588a649e7335002b2
=======
>>>>>>> bcf5f6c8e0a86ded4c21f2d588a649e7335002b2
>>>>>>> bb1fcb66a86ade160be6543f0be5a1f156d65fee

            GetParametersFromAsset(m_UnitAsset);
            print(m_CurrentDamage);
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
                }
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
