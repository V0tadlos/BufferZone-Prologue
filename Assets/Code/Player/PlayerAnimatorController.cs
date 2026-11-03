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
        }

        private void Update()
        {
            float m_SpeedLRVvod = m_PlayerInputAction.SpeedLRVvod;
            float m_SpeedUDVvod = m_PlayerInputAction.SpeedUDVvod;
            bool m_SpeedJumpVvod = m_PlayerInputAction.JumpVvod;
            bool m_GroundCheck = m_PlayerInputAction.GroundCheck;
            print($"GroundCheck {m_GroundCheck}");

            // Берем актуальный enum направления из нашего скрипта
            m_Direction currentDir = m_ViewController.CurrentDirection;

            /*IsMoving = false;
            m_Animator.SetBool("IsWalkForward", IsMoving);
            m_Animator.SetBool("IsWalkUpRight", IsMoving);
            m_Animator.SetBool("IsWalkUpLeft", IsMoving);
            m_Animator.SetBool("IsWalkDownRight", IsMoving);
            m_Animator.SetBool("IsWalkDownLeft", IsMoving);*/

            // Новый свич, гугл подсказал.
            string targetAnimation = (m_SpeedLRVvod, m_SpeedUDVvod, 
                                        currentDir, m_SpeedJumpVvod,m_GroundCheck) switch
            {
                //Прыжок
                //Знак подчеркивания означает любое значение.
                (_, _, _, _, false) => "IsJump",
                (_, _, _, true,true) => "IsJump",

                // Движение строго по горизонтали (или по диагонали в сторону взгляда)
                (not 0, 0, m_Direction.Right or m_Direction.Left,false, true) => "IsWalkForward",
                (> 0, > 0, m_Direction.Right, false, true)                      => "IsWalkForward",
                (> 0, < 0, m_Direction.Right, false, true)                      => "IsWalkForward",
                (< 0, > 0, m_Direction.Left, false, true)                       => "IsWalkForward",
                (< 0, < 0, m_Direction.Left, false, true)                       => "IsWalkForward",

                // Движение строго вверх/вниз при взгляде вправо
                (0, > 0, m_Direction.Right, false, true)                        => "IsWalkUpRight",
                (0, < 0, m_Direction.Right, false, true)                        => "IsWalkDownRight",

                // Движение строго вверх/вниз при взгляде влево
                (0, > 0, m_Direction.Left, false, true)                         => "IsWalkUpLeft",
                (0, < 0, m_Direction.Left, false, true)                         => "IsWalkDownLeft",

                // Если персонаж стоит на месте
                _ => null
            };

            // Обновляем флаг движения
            IsMoving = targetAnimation != null;

            // Обновляем все параметры аниматора одновременно за один кадр
            m_Animator.SetBool("IsJump", targetAnimation == "IsJump");
            m_Animator.SetBool("IsWalkForward", targetAnimation == "IsWalkForward");
            m_Animator.SetBool("IsWalkUpRight", targetAnimation == "IsWalkUpRight");
            m_Animator.SetBool("IsWalkUpLeft", targetAnimation == "IsWalkUpLeft");
            m_Animator.SetBool("IsWalkDownRight", targetAnimation == "IsWalkDownRight");
            m_Animator.SetBool("IsWalkDownLeft", targetAnimation == "IsWalkDownLeft");

            Debug.Log($"Анимация: {targetAnimation}. На земле: {m_GroundCheck}. Кнопка прыжка: {m_SpeedJumpVvod}");

        }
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
}
