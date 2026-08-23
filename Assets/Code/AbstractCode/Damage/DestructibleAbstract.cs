using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace  AbstractCode
{
    /// <summary>
    /// Код отвечает за здоровье(пополнение, уменьшение, бессмертие).
    /// Требует для работы EnemyAsset.
    /// ImpactEffect по желанию.
    /// </summary>
    public abstract class DestructibleAbstract : MonoBehaviour
    {
        [Header("DestructibleAbstract.")]


        [Header("EnemyAsset с настроками.")]
        [SerializeField] private EnemyAssetsAbstract asset;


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

        [Header("Префаб, эффекты уничтожения.")]
        [SerializeField] protected ImpactEffectAbstract m_ExplosionPrefab;

        [Header("Кол-во очков за уничтожение.")]
        [SerializeField] protected int m_ScoreValue;
        public int ScoreValue => m_ScoreValue;

        



        protected virtual void Awake()
        {
            m_CurrentHitPoints = m_HitPoints;
            GetParametersFromAsset(asset);
        }

        public void ApplyDamage(int damage)
        {
            if (m_Indestructible == true)
            {
                return;
            }
            m_CurrentHitPoints -= damage;

            if (m_CurrentHitPoints < 0)
            {
                OnDeath();
            }
        }

        public void AddHitPoints(float hp)
        {
            m_CurrentHitPoints = (int)Mathf.Clamp(m_CurrentHitPoints + hp, 0, m_HitPoints);
        }

        protected virtual void OnDeath()
        {
            if (m_ExplosionPrefab != null)
            {
                var explosion = Instantiate(m_ExplosionPrefab.gameObject);
                explosion.transform.position = transform.position;
            }

            Destroy(gameObject);

            m_EventOnDeath?.Invoke();
        }

        protected void GetParametersFromAsset(EnemyAssetsAbstract asset)
        {
            m_Indestructible = asset.indestructible;
            m_HitPoints = asset.hitPoints;
            m_Armor = asset.armor;
            m_ScoreValue = asset.score;
        }
    }
}
