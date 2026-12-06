using UnityEngine;
using AbstractCode;

namespace BufferZonePrologue
{
    public class Zad5 : MonoBehaviour
    {
        private Collider m_Collder;
        private void Awake()
        {
            m_Collder = GetComponent<Collider>();
        }
        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerInputAction>() != null)
            {
                if(HUD.Instance != null)
                {
                    HUD.Instance.m_Zad1Text.gameObject.SetActive(false);
                    HUD.Instance.m_Zad2Text.gameObject.SetActive(false);
                    HUD.Instance.m_Zad3Text.gameObject.SetActive(false);
                    HUD.Instance.m_Zad4Text.gameObject.SetActive(false);
                    HUD.Instance.m_Zad5Text.gameObject.SetActive(true);
                }else
                {
                    print("HUD.Instance null");
                }
            }
        }
        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<PlayerInputAction>() != null)
            {
                m_Collder.gameObject.SetActive(false);
                HUD.Instance.m_Zad5Text.gameObject.SetActive(false);
            }
        }
    }
}
