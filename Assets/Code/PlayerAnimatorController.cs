using UnityEngine;
using UnityEngine.Events;
using AbstractCode;


namespace BufferZonePrologue
{
    /// <summary>
    /// Код для взаимодействия с аниматором персонажа.
    /// </summary>
    public class PlayerAnimatorController : MonoBehaviour
    {
        [Header("PlayerAnimatorController.")]

        //Аниматор персонажа.
        private Animator m_Animator;

        //Скрипт управления персонажем.
        private PlayerInputAction m_PlayerInputAction;

        //Флаг движения.
        private bool IsMoving;

        private void Awake()
        {
            m_Animator = GetComponent<Animator>();
            m_PlayerInputAction = GetComponent<PlayerInputAction>();
        }

        private void Update()
        {
            float m_SpeedLRVvod = m_PlayerInputAction.SpeedLRVvod;
            float m_SpeedUDVvod = m_PlayerInputAction.SpeedUDVvod;


            switch (m_SpeedLRVvod, m_SpeedUDVvod)
            {
                case (m_SpeedLRVvod: > 0, m_SpeedUDVvod: 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunForward", IsMoving);
                    break;
                /*case (m_SpeedLRVvod: < 0, m_SpeedUDVvod: 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunBack", IsMoving);
                    break;*/
                case (m_SpeedLRVvod: 0, m_SpeedUDVvod: < 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunUp", IsMoving);
                    break;
                case (m_SpeedLRVvod: 0, m_SpeedUDVvod: > 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunDown", IsMoving);
                    break;
                case (m_SpeedLRVvod: > 0, m_SpeedUDVvod: > 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunForward", IsMoving);
                    break;
                /*case (m_SpeedLRVvod: < 0, m_SpeedUDVvod: < 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunBack", IsMoving);
                    break;*/
                case (m_SpeedLRVvod: > 0, m_SpeedUDVvod: < 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunForward", IsMoving);
                    break;
                /*case (m_SpeedLRVvod: < 0, m_SpeedUDVvod: > 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunBack", IsMoving);
                    break;*/


                default:
                    IsMoving = false;
                    m_Animator.SetBool("IsRunForward", IsMoving);
                    //m_Animator.SetBool("IsRunBack", IsMoving);
                    m_Animator.SetBool("IsRunUp", IsMoving);
                    m_Animator.SetBool("IsRunDown", IsMoving);
                    break;
            }
        }
    }
}
