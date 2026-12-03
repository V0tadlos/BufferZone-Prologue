using UnityEngine;
using BufferZonePrologue;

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
    }
}
