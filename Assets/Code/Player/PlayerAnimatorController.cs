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

        private ViewController m_ViewController;

        private void Awake()
        {
            m_Animator = GetComponent<Animator>();
            m_PlayerInputAction = GetComponent<PlayerInputAction>();
            m_ViewController = GetComponent<ViewController>();

            //m_PlayerInputAction.m_JumpVvod.AddListener(PlayerJumpAnimation);
        }

        private void Update()
        {
            float m_SpeedLRVvod = m_PlayerInputAction.SpeedLRVvod;
            float m_SpeedUDVvod = m_PlayerInputAction.SpeedUDVvod;
            bool m_GroundChecking = m_PlayerInputAction.GroundChecking.m_IsGroundedPublic;
            print("m_GroundChecking = " + m_GroundChecking);
            print("m_PlayerInputAction.GroundChecking = " + m_PlayerInputAction.GroundChecking.m_IsGroundedPublic);

            // Берем актуальный enum направления из нашего скрипта
            m_Direction currentDir = m_ViewController.CurrentDirection;

            //Кусок старого свича.
            /*IsMoving = false;
            m_Animator.SetBool("IsWalkForward", IsMoving);
            m_Animator.SetBool("IsWalkUpRight", IsMoving);
            m_Animator.SetBool("IsWalkUpLeft", IsMoving);
            m_Animator.SetBool("IsWalkDownRight", IsMoving);
            m_Animator.SetBool("IsWalkDownLeft", IsMoving);*/
            PlayerWalkingAnimation(m_SpeedLRVvod, m_SpeedUDVvod, currentDir);
            //if(m_GroundChecking == true && m_Animator.GetBool("IsJump") == true)
            //{
                //print(m_Animator.GetBool("IsJump"));
                //m_Animator.SetBool("IsJump", false);
            //}
        }

        private void OnDestroy()
        {
            //m_PlayerInputAction.m_JumpVvod.RemoveListener(PlayerJumpAnimation);
        }
        private void PlayerWalkingAnimation(float SpeedLRVvod,float SpeedUDVvod, m_Direction currentDir)
        {
            // Новый свич, гугл подсказал.
            string targetAnimation = (SpeedLRVvod, SpeedUDVvod, currentDir) switch
            {

                // Движение строго по горизонтали (или по диагонали в сторону взгляда)
                (not 0, _, _) => "IsWalkForward",

                // Движение строго вверх/вниз при взгляде вправо
                (0, > 0, m_Direction.Right) => "IsWalkUpRight",
                (0, < 0, m_Direction.Right) => "IsWalkDownRight",

                // Движение строго вверх/вниз при взгляде влево
                (0, > 0, m_Direction.Left) => "IsWalkUpLeft",
                (0, < 0, m_Direction.Left) => "IsWalkDownLeft",

                // Если персонаж стоит на месте
                _ => null
            };


            // Обновляем флаг движения
            IsMoving = targetAnimation != null;

            // Обновляем все параметры аниматора одновременно за один кадр
            m_Animator.SetBool("IsWalkForward", targetAnimation == "IsWalkForward");
            m_Animator.SetBool("IsWalkUpRight", targetAnimation == "IsWalkUpRight");
            m_Animator.SetBool("IsWalkUpLeft", targetAnimation == "IsWalkUpLeft");
            m_Animator.SetBool("IsWalkDownRight", targetAnimation == "IsWalkDownRight");
            m_Animator.SetBool("IsWalkDownLeft", targetAnimation == "IsWalkDownLeft");

            //Старый свич, который я сам написал
            /*switch (m_SpeedLRVvod, m_SpeedUDVvod, currentDir)
            {
                case (m_SpeedLRVvod: not 0, m_SpeedUDVvod: 0, m_Direction.Right or m_Direction.Left):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkForward", IsMoving);
                    break;
                case (m_SpeedLRVvod: 0, m_SpeedUDVvod: > 0, m_Direction.Right):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkUpRight", IsMoving);
                    break;
                case (m_SpeedLRVvod: 0, m_SpeedUDVvod: < 0, m_Direction.Right):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkDownRight", IsMoving);
                    break;
                case (m_SpeedLRVvod: > 0, m_SpeedUDVvod: > 0, m_Direction.Right):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkForward", IsMoving);
                    break;
                case (m_SpeedLRVvod: > 0, m_SpeedUDVvod: < 0, m_Direction.Right):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkForward", IsMoving);
                    break;
                case (m_SpeedLRVvod: 0, m_SpeedUDVvod: > 0, m_Direction.Left):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkUpLeft", IsMoving);
                    break;
                case (m_SpeedLRVvod: 0, m_SpeedUDVvod: < 0, m_Direction.Left):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkDownLeft", IsMoving);
                    break;
                case (m_SpeedLRVvod: < 0, m_SpeedUDVvod: > 0, m_Direction.Left):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkForward", IsMoving);
                    break;
                case (m_SpeedLRVvod: < 0, m_SpeedUDVvod: < 0, m_Direction.Left):
                    IsMoving = true;
                    m_Animator.SetBool("IsWalkForward", IsMoving);
                    break;

                default:

                    break;

            }*/
        }

        private void PlayerJumpAnimation()
        {
            if (m_PlayerInputAction.GroundChecking.m_IsGroundedPublic == true)
            {
                m_Animator.SetBool("IsJump", true);
            }
            else 
            {
                m_Animator.SetBool("IsJump", false);
            }
        }
    }
}
