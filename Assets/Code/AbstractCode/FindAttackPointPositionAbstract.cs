using BufferZonePrologue;
using UnityEngine;

namespace AbstractCode
{
    public abstract class FindAttackPointPositionAbstract : MonoBehaviour
    {
        [Header("FindAttackPointPositionAbstract.")]
        [Header("Трансформ игрока.")]
        protected Transform m_Player;

        [Header("Ассет Врага.")]
        [SerializeField] protected UnitAsset m_UnitAsset;


        [Header("Скорость ходьбы врага.")]
        protected float m_EnemySpeed;

        [Header("точка, которую занял этот бот.")]
        protected AttackPointPositionAbstract m_MyPoint;

        [Header("коллайдер зоны видимости врага.")]
        [SerializeField] protected VisualZoneAbstract m_VisualZone; 

        [Header("игрок в зоне — да/нет.")]
        protected bool m_SeePlayer; 

        private void Awake()
        {
            var playerInput = FindAnyObjectByType<PlayerInputAction>();
            m_Player = playerInput.transform;
            m_EnemySpeed = m_UnitAsset.moveWalkingSpeed;

            m_VisualZone.OnEnter.AddListener(OnPlayerEnterZone);
            m_VisualZone.OnExit.AddListener(OnPlayerExitZone);
        }


        private void OnPlayerEnterZone()
        {
            m_SeePlayer = true;
        }

        private void OnPlayerExitZone()
        {
            m_SeePlayer = false;
        }

        void Update()
        {
            // игрока нет в зоне — бот спит, точку не ищем
            if (m_SeePlayer == false)
            {
                // если бот уже шёл куда-то, забываем точку
                if (m_MyPoint != null)
                {
                    m_MyPoint.m_Busy = false;
                    m_MyPoint = null;
                }
                return;
            }

            // точки ещё нет — ищем свободную
            if (m_MyPoint == null)
            {
                AttackPointPositionAbstract[] points =
                    m_Player.GetComponentsInChildren<AttackPointPositionAbstract>();

                float bestDist = float.MaxValue;
                foreach (AttackPointPositionAbstract p in points)
                {
                    if (p.m_Busy) continue; // занята — пропускаем

                    float dist = Vector3.Distance(transform.position, p.transform.position);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        m_MyPoint = p;
                    }
                }

                if (m_MyPoint != null)
                    m_MyPoint.m_Busy = true;

                return; // нашли (или не нашли) — в этом кадре больше ничего не делаем
            }

            // идём к точке по двум осям (Y оставляем как есть)
            Vector3 target = m_MyPoint.transform.position;
            target.y = transform.position.y;

            transform.position = Vector3.MoveTowards(
                transform.position, target, m_EnemySpeed * Time.deltaTime);

            if (transform.position == target) return;

            // поворачиваемся в сторону движения
            Vector3 dir = target - transform.position;
            transform.rotation = Quaternion.LookRotation(dir);
        }

        void OnDestroy()
        {
            if (m_MyPoint != null)
                m_MyPoint.m_Busy = false;
            m_VisualZone.OnEnter.RemoveListener(OnPlayerEnterZone);
            m_VisualZone.OnExit.RemoveListener(OnPlayerExitZone);
        }
    }
}

