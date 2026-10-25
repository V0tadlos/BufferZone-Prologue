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

        [Header("Ассет с настройками персонажа.")]
        [SerializeField] private UnitAsset m_UnitAsset;
        private float m_PlayerWalkingSpeed;

        private Animator m_Animator;

        //TODO: Нереализован бег персонажа, скорость которого берем из UnitAsset
        private float m_PlayerRunningSpeed;

        private float m_JumpHeight;
        private Rigidbody m_Rigidbody;

        private void Awake()
        {
            m_Animator = GetComponent<Animator>();
            m_Rigidbody = GetComponent<Rigidbody>();

            m_PlayerWalkingSpeed = m_UnitAsset.moveWalkingSpeed;

            m_PlayerRunningSpeed = m_UnitAsset.moveRunningSpeed;

            m_JumpHeight = m_UnitAsset.jumpHeight;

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

        private void FixedUpdate()
        {
            PlayerControl();
        }

        private void PlayerControl()
        {
            //левоПраво
            float speedLR = m_PlayerInputActions.Keyboard.MoveUpDown.ReadValue<float>();

            //вверхВниз
            float speedUD = m_PlayerInputActions.Keyboard.MoveLeftRight.ReadValue<float>();

            //Вектор направления движения.
            Vector3 moveDirection = new Vector3(speedUD, 0f, speedLR);

            //Нормализуем вектор для движения по двум осям.
            //magnitude - длина вектора, выраженная одним числом
            //Normalize делает длину вектора равной 1.
            if (moveDirection.magnitude > 1f)
            {
                moveDirection.Normalize();
            }

            //Применяем движение.
            Vector3 translation = moveDirection * m_PlayerWalkingSpeed * Time.fixedDeltaTime;
            gameObject.transform.Translate(translation);

            bool IsMoving;

            switch (LR: speedLR, UD: speedUD)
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
            float jumpHeight = m_PlayerInputActions.Keyboard.MoveJump.ReadValue<float>();

            gameObject.transform.Translate(new Vector3(0, (jumpHeight / 10), 0));//x,y,z
        }
    }
}
