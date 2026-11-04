using AbstractCode;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using static AbstractCode.ViewControllerAbstract;

namespace BufferZonePrologue
{
    /// <summary>
    /// Скрипт управления персонажем.
    /// </summary>
    public class PlayerInputAction : MonoBehaviour
    {
        [Header("PlayerInputActions.")]
        AutoPlayerInputActions m_PlayerInputActions;

        [Header("Ассет с настройками персонажа.")]
        [SerializeField] private UnitAsset m_UnitAsset;

        //Скорость ходьбы персонажа.
        private float m_PlayerWalkingSpeed;

        //Скорость бега персонажа.
        private float m_PlayerRunningSpeed;


        //TODO: Нереализован бег персонажа, скорость которого берем из UnitAsset

        //Высота прыжка персонажа.
        private float m_JumpHeight;

        //Rigidbody персонажа.
        private Rigidbody m_Rigidbody;

        //Проверка земли.
        private GroundCheck m_GroundChecking;
        public GroundCheck GroundChecking => m_GroundChecking;

        //Переменные для ввода.
        private float m_SpeedLRVvod;
        public float SpeedLRVvod => m_SpeedLRVvod;
        private float m_SpeedUDVvod;
        public float SpeedUDVvod => m_SpeedUDVvod;

        public UnityEvent m_JumpVvod;
        

        //Контроллер, который следит за направлением персонажа.
        private ViewController m_ViewController;
        private void Awake()
        {
            m_Rigidbody = GetComponent<Rigidbody>();

            m_GroundChecking = GetComponentInChildren<GroundCheck>();

            m_PlayerWalkingSpeed = m_UnitAsset.moveWalkingSpeed;

            m_PlayerRunningSpeed = m_UnitAsset.moveRunningSpeed;

            m_JumpHeight = m_UnitAsset.jumpHeight;

            m_PlayerInputActions = new AutoPlayerInputActions();

            m_ViewController = GetComponent<ViewController>();

            m_JumpVvod.AddListener(JumpControl);
        }

        private void Update()
        {
            //прыжок
            /*Для Новой системы ввода (New Input System) правильный подход для одиночных действий
             * (прыжок, выстрел, удар) — использовать свойство .triggered вместо ReadValue<float>().*/
            if (m_PlayerInputActions.Keyboard.MoveJump.triggered)
            {
                m_JumpVvod.Invoke();
            }

            //левоПраво
            m_SpeedLRVvod = m_PlayerInputActions.Keyboard.MoveLeftRight.ReadValue<float>(); 

            //вверхВниз
            m_SpeedUDVvod = m_PlayerInputActions.Keyboard.MoveUpDown.ReadValue<float>();
        }

        private void FixedUpdate()
        {
            PlayerControl();
            
        }

        private void OnDestroy()
        {
            m_JumpVvod.RemoveListener(JumpControl);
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
      
        private void PlayerControl()
        {
            Vector3 moveDirection = new Vector3();
            if (m_ViewController.CurrentDirection == m_Direction.Right)
            {
                //Вектор направления движения.Переменные m_SpeedUDVvod и m_SpeedLRVvod перенес вверх в Update.
                moveDirection = new Vector3(-m_SpeedUDVvod, 0f, m_SpeedLRVvod);
            }

            if(m_ViewController.CurrentDirection == m_Direction.Left)
            {
                //Вектор направления движения.Переменные m_SpeedUDVvod и m_SpeedLRVvod перенес вверх в Update.
                moveDirection = new Vector3(m_SpeedUDVvod, 0f, -m_SpeedLRVvod);
            }
           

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

            if(m_ViewController != null)
            {
                m_ViewController.CheckRotation(m_SpeedLRVvod);
            }
        }
        private void JumpControl()
        {
            //прыжок
            if (m_GroundChecking != null)
            {
                switch (m_GroundChecking.m_IsGroundedPublic)
                {
                    case (true):

                        // Сбрасываем текущую вертикальную скорость падения/движения по Y перед толчком,
                        // чтобы прыжок всегда был стабильным и одинаковым по высоте
                        m_Rigidbody.linearVelocity =
                            new Vector3(m_Rigidbody.linearVelocity.x, 0f, m_Rigidbody.linearVelocity.z);
                        m_Rigidbody.AddForce(Vector3.up * m_JumpHeight * m_Rigidbody.mass, ForceMode.Impulse);
                        if (m_ViewController.CurrentDirection == m_Direction.Right)
                        {
                            m_Rigidbody.AddForce(Vector3.right * (m_JumpHeight / 2) * m_Rigidbody.mass, ForceMode.Impulse);
                        }
                        if (m_ViewController.CurrentDirection == m_Direction.Left)
                        {
                            m_Rigidbody.AddForce(Vector3.left * (m_JumpHeight / 2) * m_Rigidbody.mass, ForceMode.Impulse);
                        }
                        OnEnable();
                        break;



                    case (false):
                        OnDisable();
                        break;

                }
            }
            else
            {
                Debug.Log("Маркер проверки земли с дочернего обьекта GrounCheck не подцепился.");
            }
        }
    }
}
