using UnityEngine;
using AbstractCode;

namespace BufferZonePrologue
{
    public class DamageZoneSingleTest : DamageZoneSingleAbstract
    {
        protected new void OnTriggerEnter(Collider collision)
        {
            var dest = collision.GetComponentInParent<DestructibleAbstract>();
<<<<<<< HEAD
<<<<<<< HEAD
=======
            print(dest);
>>>>>>> bcf5f6c8e0a86ded4c21f2d588a649e7335002b2
=======
            print(dest);
>>>>>>> bcf5f6c8e0a86ded4c21f2d588a649e7335002b2
            dest.ApplyDamage(m_Damage);
        }
    }
}
