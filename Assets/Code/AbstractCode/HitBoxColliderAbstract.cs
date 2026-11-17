using UnityEngine;

namespace AbstractCode
{
    /// <summary>
    /// Скрипт упраляет триггерами на руках/ногах отвечающими за урон
    /// </summary>
    public class HitBoxColliderAbstract : MonoBehaviour
    {
        [Header("HitBoxColliderAbstract.")]

        [Header("UnitAsset с настройками.")]
        [SerializeField] protected UnitAsset m_UnitAsset;

        [Header("Коллайдер правой руки.")]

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

            GetParametersFromAsset(m_UnitAsset);
            m_ColliderRightHand.enabled = false;
            m_ColliderLeftHand.enabled = false;
            m_ColliderLeg.enabled = false;
        }

        /// <summary>
        /// Берем параметры из asseta
        /// </summary>
        /// <param name="asset">asset персонажа, на котором весит скрипт.</param>
        protected void GetParametersFromAsset(UnitAsset asset)
        {
            m_DamageRightHand = asset.damageRightHand;
            m_DamageLeftHand = asset.damageLeftHand;
            m_DamageLeg = asset.damageLeg;
        }
    }
}
