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

        [Header("Скорость ходьбы персонажа.")]
        private float m_PlayerWalkingSpeed;

        [Header("Скорость бега персонажа.")]
        private float m_PlayerRunningSpeed;

        [Header("Аниматор персонажа.")]
        private Animator m_Animator;

        //TODO: Нереализован бег персонажа, скорость которого берем из UnitAsset

        [Header("Высота прыжка персонажа.")]
        private float m_JumpHeight;

        [Header("Rigidbody персонажа.")]
        private Rigidbody m_Rigidbody;

        [Header("Проверка земли.")]
        private GroundCheck m_GroundCheck;

        [Header("Переменные для ввода.")]
        private float speedLR;
        private float speedUD;
        private bool jump;

        private void Awake()
        {
            m_Animator = GetComponent<Animator>();
            m_Rigidbody = GetComponent<Rigidbody>();
            m_GroundCheck = GetComponentInChildren<GroundCheck>();

            m_PlayerWalkingSpeed = m_UnitAsset.moveWalkingSpeed;

            m_PlayerRunningSpeed = m_UnitAsset.moveRunningSpeed;

            m_JumpHeight = m_UnitAsset.jumpHeight;

            m_PlayerInputActions = new AutoPlayerInputActions();

        }

        private void Update()
        {
            //прыжок
            /*Для Новой системы ввода (New Input System) правильный подход для одиночных действий
             * (прыжок, выстрел, удар) — использовать свойство .triggered вместо ReadValue<float>().*/
            if (m_PlayerInputActions.Keyboard.MoveJump.triggered)
            {
                //Флаг прыжка.
                jump = true;
            }

            //левоПраво
            speedLR = m_PlayerInputActions.Keyboard.MoveUpDown.ReadValue<float>();

            //вверхВниз
            speedUD = m_PlayerInputActions.Keyboard.MoveLeftRight.ReadValue<float>();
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


            //Вектор направления движения.Переменные speedUD и speedLR перенес вверх в Update.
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

            switch (speedLR, speedUD)
            {
                case (speedLR: > 0, speedUD: 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunForward", IsMoving);
                    break;
                case (speedLR: < 0, speedUD: 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunBack", IsMoving);
                    break;
                case (speedLR: 0, speedUD: < 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunUp", IsMoving);
                    break;
                case (speedLR:  0, speedUD: > 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunDown", IsMoving);
                    break;
                case (speedLR: > 0, speedUD: > 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunForward", IsMoving);
                    break;
                case (speedLR: < 0, speedUD: < 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunBack", IsMoving);
                    break;
                case (speedLR: > 0, speedUD: < 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunForward", IsMoving);
                    break;
                case (speedLR: < 0, speedUD: > 0):
                    IsMoving = true;
                    m_Animator.SetBool("IsRunBack", IsMoving);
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
            if (m_GroundCheck != null)
            {
                if (m_GroundCheck.m_IsGrounderPublic == true && jump == true)
                {
                    // Сбрасываем текущую вертикальную скорость падения/движения по Y перед толчком,
                    // чтобы прыжок всегда был стабильным и одинаковым по высоте
                    m_Rigidbody.linearVelocity =
                        new Vector3(m_Rigidbody.linearVelocity.x, 0f, m_Rigidbody.linearVelocity.z);
                    m_Rigidbody.AddForce(Vector3.up * m_JumpHeight * m_Rigidbody.mass, ForceMode.Impulse);
                }

            }
            else
            {
                Debug.Log("Маркер проверки земли с дочернего обьекта GrounCheck не подцепился.");
            }
            //Сбрасываем флаг прыжка.
            jump = false;



        }
    }
}
