using BufferZonePrologue;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace AbstractCode
{
    /// <summary>
    /// Скрипт зоны видимости врага.
    /// </summary>
    public abstract class VisualZoneAbstract : MonoBehaviour
    {
        public UnityEvent OnEnter;
        public UnityEvent OnExit;

        private void OnTriggerEnter(Collider other)
        { 
            if(other.TryGetComponent<PlayerInputAction>(out _))
            {
                OnEnter?.Invoke();
            }
        }
        private void OnTriggerStay(Collider other)
        {
            if (other.TryGetComponent<PlayerInputAction>(out _))
            {
                DestructiblePlayer dest = other.GetComponent<DestructiblePlayer>();
                if (dest != null)
                {
                    if (dest.HitPoints <= 0)
                    {
                        print("Vih");
                        OnExit?.Invoke();
                        return;
                    }
                }
            }
        }
        private void OnTriggerExit(Collider other)
        {
            if(other.TryGetComponent<PlayerInputAction>(out _)) 
            {
                OnExit?.Invoke();
            }
        }
    }

}
