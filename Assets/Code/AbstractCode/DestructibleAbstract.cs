using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using BufferZonePrologue;

namespace  AbstractCode
{
    /// <summary>
    /// Код отвечает за здоровье(пополнение, уменьшение, бессмертие).
    /// Требует для работы UnitAsset.
    /// ImpactEffect по желанию.
    /// </summary>
    public abstract class DestructibleAbstract : MonoBehaviour
    {
        [Header("DestructibleAbstract.")]


        [Header("UnitAsset с настроками.")]
        [SerializeField] private UnitAsset asset;


        [Header("Объект игнорирует повреждения.")]
        protected bool m_Indestructible;
        public bool IsIndestructible => m_Indestructible;


        [Header("Стартовое кол-во хитпоинтов.")]
        protected int m_HitPoints;


        [Header("Текущие хит поинты.")]
        protected int m_CurrentHitPoints;
        public int HitPoints => m_CurrentHitPoints;


        [Header("Броня.")]
        protected int m_Armor;


        [Header("Событие смерти обьекта.")]
        [SerializeField] protected UnityEvent m_EventOnDeath;
        public UnityEvent EventOnDeath => m_EventOnDeath;

        protected bool m_IsDead = false;

        [Header("Событие получения урона.")]
        [SerializeField] protected UnityEvent m_EventOnDamage;
        public UnityEvent EventOnDamage => m_EventOnDamage;
        [Header("Событие пополнения здоровья.")]
        [SerializeField] protected UnityEvent m_EventAddHitPoints;
        public UnityEvent EventAddHitPoints => m_EventAddHitPoints;


        [Header("Префаб, эффекты уничтожения.")]
        [SerializeField] protected ImpactEffectAbstract m_ExplosionPrefab;


        [Header("Кол-во очков за уничтожение.")]
        [SerializeField] protected int m_ScoreValue;
        public int ScoreValue => m_ScoreValue;

        protected virtual void Awake()
        {
            GetParametersFromAsset(asset);
            m_CurrentHitPoints = m_HitPoints;
        }
        /// <summary>
        /// Делает бессмертным, неуничтожаемым.
        /// </summary>
        public void SetIndestructibleOn()
        {
            m_Indestructible = true;
        }
        /// <summary>
        /// Выключает бессмертие, неучтожаемость.
        /// </summary>
        public void SetIndestructibleOff()
        {
            m_Indestructible = false;
        }
        /// <summary>
        /// Ловит урон.
        /// </summary>
        /// <param name="damage">Количество урона.</param>
        public void ApplyDamage(int damage)
        {
            if (m_Indestructible == true || m_IsDead ==true)
            {
                return;
            }
            int takeDamage =  damage - m_Armor;

            if (takeDamage > 0)
            {
                m_CurrentHitPoints -= takeDamage;
                if(m_CurrentHitPoints <= 0)
                {
                    m_CurrentHitPoints = 0;
                    OnDeath();
                } else
                {
                    m_EventOnDamage?.Invoke();
                }
            }
        }
        /// <summary>
        /// Добавляет хитпоинты.
        /// </summary>
        /// <param name="hp">Количество хитпоинтов.</param>
        public void AddHitPoints(int hp)
        {
            //m_CurrentHitPoints = (int)Mathf.Clamp(m_CurrentHitPoints + hp, 0, m_HitPoints);
            m_CurrentHitPoints = m_CurrentHitPoints + hp; 
            if(m_CurrentHitPoints >= 100)
            {
                m_CurrentHitPoints = 100;
            }
            m_EventAddHitPoints?.Invoke();
        }

        /// <summary>
        /// Смерть обьекта. 
        /// </summary>
        protected virtual void OnDeath()
        {
            if (m_IsDead)
            { 
                return; 
            }
            m_IsDead = true;

            if (m_ExplosionPrefab != null)
            {
                var explosion = Instantiate(m_ExplosionPrefab.gameObject);
                explosion.transform.position = transform.position;
            }

            //Destroy(gameObject);

            m_EventOnDeath?.Invoke();
        }

        /// <summary>
        /// Берет параметры этого обьекта из ассета.
        /// </summary>
        /// <param name="asset">Ассет обьекта с параметрами.</param>
        protected void GetParametersFromAsset(UnitAsset asset)
        {
            m_Indestructible = asset.indestructible;
            m_HitPoints = asset.hitPoints;
            m_Armor = asset.armor;
            m_ScoreValue = asset.score;
        }
    }
}
