using UnityEngine;

namespace AbstractCode
{
    /// <summary>
    /// Код создает зону, которая наносит разовый урон. 
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public abstract class DamageZoneSingleAbstract : MonoBehaviour
    {
        [Header("DamageZoneSingleAbstract.")]

        [Header("Кол-во урона в зоне.")]
        [SerializeField] protected int m_Damage;
        protected void OnTriggerEnter(Collider collision)
        {
            var dest = collision.GetComponentInParent<DestructibleAbstract>();
            dest.ApplyDamage(m_Damage);
        }
    }
}
