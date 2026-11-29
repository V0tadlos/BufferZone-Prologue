using UnityEngine;
using BufferZonePrologue;


namespace AbstractCode
{
    /// <summary>
    /// Код вешать на точку плеера, для определения врагом позиции для атаки.
    /// </summary>
    public abstract class AttackPointPositionAbstract : MonoBehaviour
    {
        [Header("AttackPointPositionAbstract.")]
        // занята ли точка
        public bool m_Busy;
    }
}


