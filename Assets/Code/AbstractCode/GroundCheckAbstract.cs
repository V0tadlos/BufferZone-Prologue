using UnityEngine;

namespace AbstractCode
{
    /// <summary>
    /// Код проверяет наличие земли под ногами через коллайдеры.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public abstract class GroundCheckAbstract : MonoBehaviour
    {
        [Header("GroundCheckAbstract.")]
        protected bool m_IsGrounded;
        //protected Collider m_GroundCheckCollider;

        protected void OnTriggerEnter(Collider collision)
        {
            // Игнорируем, если столкнулись с самим собой, своим родителем 
            // или любым объектом внутри нашей иерархии
            if (collision.transform.IsChildOf(this.transform) || this.transform.IsChildOf(collision.transform))
            {
                return;
            }

            print("Voshol" + collision);
            if (collision.transform.root != this.transform.root)
            {
                m_IsGrounded = true;
            }
                
        }
        protected void OnTriggerStay(Collider collision)
        {
            // Игнорируем, если столкнулись с самим собой, своим родителем 
            // или любым объектом внутри нашей иерархии
            if (collision.transform.IsChildOf(this.transform) || this.transform.IsChildOf(collision.transform))
            {
                return;
            }

            print("stay" + collision);
            if (collision.transform.root != this.transform.root)
            {
                m_IsGrounded = true;
            }
        }
        protected void OnTriggerExit(Collider collision)
        {
            // Игнорируем, если столкнулись с самим собой, своим родителем 
            // или любым объектом внутри нашей иерархии
            if (collision.transform.IsChildOf(this.transform) || this.transform.IsChildOf(collision.transform))
            {
                return;
            }

            print("exit" + collision);
            if (collision.transform.root != this.transform.root)
            {
                m_IsGrounded = false;
            }
           
        }
    }
}
