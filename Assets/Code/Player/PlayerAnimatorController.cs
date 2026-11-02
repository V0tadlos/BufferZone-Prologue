using AbstractCode;
using UnityEngine;
using UnityEngine.Events;
using static AbstractCode.ViewControllerAbstract;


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

            var m_CurrentDirection = GetComponent<ViewControllerAbstract>().CurrentDirection;

            IsMoving = false;
            m_Animator.SetBool("IsWalkForward", IsMoving);
            m_Animator.SetBool("IsWalkUpRight", IsMoving);
            m_Animator.SetBool("IsWalkUpLeft", IsMoving);
            m_Animator.SetBool("IsWalkDownRight", IsMoving);
            m_Animator.SetBool("IsWalkDownLeft", IsMoving);

            switch (m_SpeedLRVvod, m_SpeedUDVvod, m_CurrentDirection)
            {
                case (m_SpeedLRVvod: not 0, m_SpeedUDVvod: 0, m_Direction.Right or m_Direction.Left):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkForward", IsMoving);
                    print($"LRV = {m_SpeedLRVvod} , {m_SpeedUDVvod}");
                    break;
                case (m_SpeedLRVvod: 0, m_SpeedUDVvod: > 0, m_Direction.Right):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkUpRight", IsMoving);
                    print($"LRV = {m_SpeedLRVvod} , {m_SpeedUDVvod}");
                    break;
                case (m_SpeedLRVvod: 0, m_SpeedUDVvod: < 0, m_Direction.Right):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkDownRight", IsMoving);
                    print($"LRV = {m_SpeedLRVvod} , {m_SpeedUDVvod}");
                    break;
                case (m_SpeedLRVvod: > 0, m_SpeedUDVvod: > 0, m_Direction.Right):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkForward", IsMoving);
                    print($"LRV = {m_SpeedLRVvod} , {m_SpeedUDVvod}");
                    break;
                case (m_SpeedLRVvod: > 0, m_SpeedUDVvod: < 0, m_Direction.Right):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkForward", IsMoving);
                    print($"LRV = {m_SpeedLRVvod} , {m_SpeedUDVvod}");
                    break;
                case (m_SpeedLRVvod: 0, m_SpeedUDVvod: > 0, m_Direction.Left):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkUpLeft", IsMoving);
                    print($"LRV = {m_SpeedLRVvod} , {m_SpeedUDVvod}");
                    break;
                case (m_SpeedLRVvod: 0, m_SpeedUDVvod: < 0, m_Direction.Left):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkDownLeft", IsMoving);
                    print($"LRV = {m_SpeedLRVvod} , {m_SpeedUDVvod}");
                    break;
                case (m_SpeedLRVvod: < 0, m_SpeedUDVvod: > 0, m_Direction.Left):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkForward", IsMoving);
                    print($"LRV = {m_SpeedLRVvod} , {m_SpeedUDVvod}");
                    break;
                case (m_SpeedLRVvod: < 0, m_SpeedUDVvod: < 0, m_Direction.Left):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkForward", IsMoving);
                    print($"LRV = {m_SpeedLRVvod} , {m_SpeedUDVvod}");
                    break;

                default:
                    
                    print($"LRV = {m_SpeedLRVvod} , {m_SpeedUDVvod}");
                    break;
            }
        }
    }
}
