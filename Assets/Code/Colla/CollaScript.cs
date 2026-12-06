using UnityEngine;
using AbstractCode;


namespace BufferZonePrologue
{
    public class CollaScript : MonoBehaviour
    {
        private const int  addHitpointsAmount = 50;
        private SoundsEnum m_CollaSound = SoundsEnum.ButtonClick;
        protected void OnTriggerEnter(Collider collision)
        {
            var dest = collision.GetComponent<DestructibleAbstract>();
            if (dest != null)
            {
                dest.AddHitPoints(addHitpointsAmount);
                Destroy(gameObject);
                m_CollaSound.Play();
            }
        }
    }
}
