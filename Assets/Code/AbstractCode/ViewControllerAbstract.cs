using UnityEngine;
using UnityEngine.Events;

namespace AbstractCode
{
    /// <summary>
    /// Скрипт определяет в какую сторону смотрит юнит.
    /// Измеряет локальную координату forward с глобальными right и left.
    /// </summary>
    public class ViewControllerAbstract : MonoBehaviour
    {
        [Header("ViewControllerAbstract.")]
        protected Vector3 m_Forward;
        protected float m_DotRight;
        protected float m_DotLeft;

        [Header("Событие при повороте направо.")]
        [SerializeField] protected UnityEvent m_LooksToTheRightEvent = new UnityEvent();

        [Header("Событие при повороте налево.")]
        [SerializeField] protected UnityEvent m_LooksToTheLeftEvent = new UnityEvent();

        //виды поворотов.
        protected enum m_Direction
        {
            None,
            Right,
            Left
        }
        //корректное
        protected m_Direction m_CurrentDirection = m_Direction.None;

        protected void Update()
        {
            //направление взгляда.
            m_Forward = transform.forward;

            //сравниваем с глобальными "right"
            m_DotRight = Vector3.Dot(m_Forward, Vector3.right);

            //сравниваем с глобальными "left"
            m_DotLeft = Vector3.Dot(m_Forward, Vector3.left);

            if(m_DotRight > 0.7f)
            {
                if(m_CurrentDirection != m_Direction.Right)
                {
                    m_CurrentDirection = m_Direction.Right;
                    m_LooksToTheRightEvent.Invoke();
                    print(m_CurrentDirection);
                }
            }
            if (m_DotLeft > 0.7f)
            {
                if (m_CurrentDirection != m_Direction.Left)
                {
                    m_CurrentDirection = m_Direction.Left;
                    m_LooksToTheLeftEvent.Invoke();
                    print(m_CurrentDirection);
                }
            } else
            {
                print(m_CurrentDirection);
            }
        }
    }
}
