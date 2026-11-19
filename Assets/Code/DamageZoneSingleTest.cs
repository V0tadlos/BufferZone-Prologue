using UnityEngine;
using AbstractCode;

namespace BufferZonePrologue
{
    public class DamageZoneSingleTest : DamageZoneSingleAbstract
    {
        protected new void OnTriggerEnter(Collider collision)
        {
            var dest = collision.GetComponentInParent<DestructibleAbstract>();
            dest.ApplyDamage(m_Damage);
        }
    }
}
