using BufferZonePrologue;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace AbstractCode
{
    /// <summary>
    /// Скрипт контролирует частоту удоров противника и тип
    /// </summary>
    public abstract class EnemyAttackControllerAbstract : MonoBehaviour
    {
        [Header("EnemyAttackControllerAbstract.")]
        //Проверка точки игрока
        private FindAttackPointPositionAbstract m_FindAttackPoint;

        [Header("Ассет с настройками этого  персонажа.")]
        [SerializeField] private UnitAsset m_Asset;

        //Скорость атаки 
        private float m_AttackSpeed;

        private Coroutine m_AttackSpeedCoroutine;

        public UnityEvent m_Attack = new UnityEvent();

        private void Awake()
        {
            m_AttackSpeed = m_Asset.attackSpeed;
            m_FindAttackPoint = GetComponent<FindAttackPointPositionAbstract>();

            m_FindAttackPoint.ReadyToAtack.AddListener(ReadyToAttack);
        }

        private void OnDestroy()
        {
            m_FindAttackPoint.ReadyToAtack.RemoveListener(ReadyToAttack);
        }

        private void ReadyToAttack()
        {
            if (m_AttackSpeedCoroutine != null)
            {
                return;
            }

            m_AttackSpeedCoroutine = StartCoroutine(TimerToAttackRoutine());
        }
        private IEnumerator TimerToAttackRoutine()
        {
            yield return new WaitForSeconds(m_AttackSpeed);

            m_Attack?.Invoke();

            m_AttackSpeedCoroutine = null;
        }
    }
}
