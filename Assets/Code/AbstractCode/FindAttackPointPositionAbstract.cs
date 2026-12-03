using BufferZonePrologue;
using UnityEngine;
using UnityEngine.Events;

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
        public UnityEvent MyPointFind = new UnityEvent();
        public UnityEvent MyPointLose = new UnityEvent();
        public UnityEvent ReadyToAtack = new UnityEvent();

        [Header("коллайдер зоны видимости врага.")]
        [SerializeField] protected VisualZoneAbstract m_VisualZone; 

        [Header("игрок в зоне — да/нет.")]
        protected bool m_SeePlayer;

        private AttackPointPositionAbstract[] m_PlayerPoints;

        private DestructibleAbstract m_Destructible;

        private void Awake()
        {
            var playerInput = FindAnyObjectByType<PlayerInputAction>();
            m_Player = playerInput.transform;
            m_PlayerPoints = m_Player.GetComponentsInChildren<AttackPointPositionAbstract>();
            m_EnemySpeed = m_UnitAsset.moveWalkingSpeed;
            m_Destructible = GetComponent<DestructibleAbstract>();

            m_VisualZone.OnEnter.AddListener(OnPlayerEnterZone);
            m_VisualZone.OnExit.AddListener(OnPlayerExitZone);
            m_Destructible.EventOnDeath.AddListener(ClearPoint);
        }


        private void OnPlayerEnterZone()
        {
            m_SeePlayer = true;
            // при входе ищем точку сразу, без задержки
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
                MyPointLose?.Invoke();
                return;
            }

            // По умолчанию дистанция до лучшей точки бесконечная
            float bestDist = float.MaxValue;

            // Если точка уже есть — запоминаем расстояние до неё (с запасом 0.5м от дёрганий)
            if (m_MyPoint != null)
            {
                bestDist = Vector3.Distance(transform.position, m_MyPoint.transform.position) - 0.5f;
            }

            // Проверяем все точки игрока на более близкую
            foreach (AttackPointPositionAbstract p in m_PlayerPoints)
            {
                // Пропускаем точки, занятые другими врагами (но свою текущую не пропускаем)
                if (p.m_Busy && p != m_MyPoint) continue;

                float dist = Vector3.Distance(transform.position, p.transform.position);
                if (dist < bestDist)
                {
                    // Освобождаем старую точку и занимаем новую
                    if (m_MyPoint != null) m_MyPoint.m_Busy = false;

                    m_MyPoint = p;
                    m_MyPoint.m_Busy = true;
                    bestDist = dist;
                }
            }


            // точки ещё нет, ищем свободную
            if (m_MyPoint == null)
            {
                return; 
            }


            MyPointFind?.Invoke();
            // идём к точке по двум осям (Y оставляем как есть)
            Vector3 target = m_MyPoint.transform.position;
            target.y = transform.position.y;

            if(target != transform.position)
            {
                transform.position = Vector3.MoveTowards(
                transform.position, target, m_EnemySpeed * Time.deltaTime);
            }else
            {
                ReadyToAtack?.Invoke();
                print("Ready");
            }

            // поворачиваемся лицом к игроку
            Vector3 lookDir = m_Player.position - transform.position;
            lookDir.y = 0f;
            transform.rotation = Quaternion.LookRotation(lookDir);
        }

        void OnDestroy()
        {
            if (m_MyPoint != null)
                m_MyPoint.m_Busy = false;
            m_VisualZone.OnEnter.RemoveListener(OnPlayerEnterZone);
            m_VisualZone.OnExit.RemoveListener(OnPlayerExitZone);
            m_Destructible.EventOnDeath.RemoveListener(ClearPoint);
        }
        private void ClearPoint()
        {
            if (m_MyPoint != null)
            {
                m_MyPoint.m_Busy = false;
                m_MyPoint = null;
            }

            enabled = false; // выключаем скрипт
        }
    }
}

