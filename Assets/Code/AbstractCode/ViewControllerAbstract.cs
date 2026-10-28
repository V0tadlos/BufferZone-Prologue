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

        protected Rigidbody m_Rigidbody;

        //виды поворотов.
        public enum m_Direction
        {
            None,
            Right,
            Left
        }
        //корректное
        protected m_Direction m_CurrentDirection = m_Direction.None;
        public m_Direction CurrentDirection => m_CurrentDirection;

        private void Awake()
        {
            m_Rigidbody = GetComponent<Rigidbody>();
        }
        /// <summary>
        /// Метод для указания направления движения и поворота персонажа.
        /// </summary>
        /// <param name="input"></param>
        public void CheckRotation(float input)
        {
            if(input > 0.1f)
            {
                if (m_CurrentDirection != m_Direction.Right)
                {
                    m_CurrentDirection = m_Direction.Right;
                    transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                    m_Rigidbody.rotation = transform.rotation;
                    print("R");
                }
            }
            if(input < -0.1f)
            {
                if (m_CurrentDirection != m_Direction.Left)
                {
                    m_CurrentDirection = m_Direction.Left;
                    transform.rotation = Quaternion.Euler(0f, 270f, 0f);
                    m_Rigidbody.rotation = transform.rotation;
                    print("L");
                }
            }
        }
    }
}
