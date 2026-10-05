using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using AbstractCode;

namespace BufferZonePrologue
{
    public class PlayerInputAction : MonoBehaviour
    {
        [Header("PlayerInputActions.")]
        AutoPlayerInputActions m_PlayerInputActions;//Скрипт управления

        [SerializeField] private UnitAsset m_UnitAsset;
        private float m_PlayerWalkingSpeed;
        //TODO: Нереализован бег персонажа, скорость которого берем из UnitAsset

        [SerializeField] private Animator m_Animator;
        private float m_PlayerRunningSpeed;
        private void Awake()
        {
            m_Animator = GetComponent<Animator>();
            m_PlayerWalkingSpeed = m_UnitAsset.moveWalkingSpeed;
            m_PlayerRunningSpeed = m_UnitAsset.moveRunningSpeed;
            m_PlayerInputActions = new AutoPlayerInputActions();

        }

        /// <summary>
        /// Отключаем управление
        /// </summary>
        private void OnDisable()
        {
            m_PlayerInputActions.Disable();
        }
        /// <summary>
        /// Bлючаем управление
        /// </summary>
        private void OnEnable()
        {
            m_PlayerInputActions.Enable();
        }

        private void Update()
        {
            PlayerControl();
        }

        private void PlayerControl()
        {
            float speedLR = 0;
            float speedUD = 0;
            bool IsMoving;

            //левоПраво
            speedLR = m_PlayerInputActions.Keyboard.MoveUpDown.ReadValue<float>();
            gameObject.transform.Translate(new Vector3(0, 0, (speedLR / 100) * m_PlayerWalkingSpeed));//x,y,z

            //вверхВниз
            speedUD = m_PlayerInputActions.Keyboard.MoveLeftRight.ReadValue<float>();
            gameObject.transform.Translate(new Vector3((speedUD / 100) * m_PlayerWalkingSpeed, 0, 0));//x,y,z

            switch ((LR: speedLR, UD: speedUD))
            {
                case (LR: > 0, UD: 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunForward", IsMoving);
                    break;
                case (LR: < 0, UD: 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunBack", IsMoving);
                    break;


                case (LR: 0, UD: < 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunUp", IsMoving);
                    break;
                case (LR:  0, UD: > 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunDown", IsMoving);
                    break;


                default:
                    IsMoving = false;
                    m_Animator.SetBool("IsRunForward", IsMoving);
                    m_Animator.SetBool("IsRunBack", IsMoving);
                    m_Animator.SetBool("IsRunUp", IsMoving);
                    m_Animator.SetBool("IsRunDown", IsMoving);
                    break;
            }

            //прыжок
            float jumpHeight;

            jumpHeight = m_PlayerInputActions.Keyboard.MoveJump.ReadValue<float>();
            gameObject.transform.Translate(new Vector3(0, (jumpHeight / 10), 0));//x,y,z
        }
    }
}
