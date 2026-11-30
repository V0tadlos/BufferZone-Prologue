using UnityEngine;
using UnityEngine.Events;

namespace AbstractCode
{
    /// <summary>
    /// Код проверяет наличие земли под ногами через коллайдеры.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public abstract class GroundCheckAbstract : MonoBehaviour
    {
        [Header("GroundCheckAbstract.")]
        [SerializeField] private string m_GroundTag = "Ground";
        protected bool m_IsGrounded;
        public bool m_IsGroundedPublic => m_IsGrounded;

        protected bool m_IsGroundedPreviousValue = false;

        public UnityEvent m_JumpFinish = new UnityEvent();

        /*protected void OnTriggerEnter(Collider collision)
        {
            // Игнорируем, если столкнулись с самим собой, своим родителем 
            // или любым объектом внутри нашей иерархии
            if (collision.transform.IsChildOf(this.transform) || this.transform.IsChildOf(collision.transform))
            {
                return;
            }

            if (collision.transform.root != this.transform.root)
            {
                m_IsGrounded = true;
            }
        }*/
        protected void OnTriggerStay(Collider collision)
        {
            // Игнорируем всё, у чего нет нужного тега
            if (collision.gameObject.CompareTag(m_GroundTag) == false)
            {
                return;
            }
            m_IsGrounded = true;
        }

        protected void OnTriggerExit(Collider collision)
        {
            if (collision.gameObject.CompareTag(m_GroundTag) == false)
            {
                return;
            }
            m_IsGrounded = false;
        }

        private void Update()
        {
            // Проверяем, сейчас true и раньше было false
            if (m_IsGrounded == true && !m_IsGroundedPreviousValue)
            {
                m_JumpFinish.Invoke();
            }

            // Обновляем предыдущее значение
            m_IsGroundedPreviousValue = m_IsGrounded;
        }
    }
}
