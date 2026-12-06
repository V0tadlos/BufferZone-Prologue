using UnityEngine;
using AbstractCode;

namespace BufferZonePrologue
{
    public class DestructiblePlayer : DestructibleAbstract
    {
        protected void Start()
        {
            HUD.Instance.Register_m_DestructiblePlayer(this);
        }
    }
}
