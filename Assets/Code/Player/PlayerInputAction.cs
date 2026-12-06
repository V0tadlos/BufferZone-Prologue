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
    public class PlayerInputAction : MonoBehaviour //TODO: Переделать в синглтон.
    {
        [Header("PlayerInputActions.")]


        AutoPlayerInputActions m_AutoPlayerInputActions;

        [Header("Ассет с настройками персонажа.")]
        [SerializeField] private UnitAsset m_UnitAsset;

        //Скорость ходьбы персонажа.
        private float m_PlayerWalkingSpeed;

        //Скорость бега персонажа.
        private float m_PlayerRunningSpeed;

        //Высота прыжка персонажа.
        private float m_JumpHeight;

        //Rigidbody персонажа.
        private Rigidbody m_Rigidbody;

        //Проверка земли.
        private GroundCheck m_GroundChecking;
        private bool isCorrectGrounded;

        //Аниматор персонажа.
        private Animator m_Animator;

        //Переменные для ввода.

        private float m_SpeedLRVvod;
        public float SpeedLRVvod => m_SpeedLRVvod;


        private float m_SpeedUDVvod;
        public float SpeedUDVvod => m_SpeedUDVvod;

        public UnityEvent m_JumpStartEvent = new UnityEvent();

        private float m_RunVvod;
        public float RunVvod => m_RunVvod;

        //Ввод боевка.
        public UnityEvent m_FightHandLeftVvod = new UnityEvent();
        public UnityEvent m_FightHandRightVvod = new UnityEvent();
        public UnityEvent m_FightKickVvod = new UnityEvent();

        //Ввод прочее
        public UnityEvent m_ActionVvod = new UnityEvent();
        public UnityEvent m_DanceVvod = new UnityEvent();

        //Контроллер, который следит за направлением персонажа.
        private ViewController m_ViewController;

        //Дестракабл игрока
        private DestructiblePlayer m_DestructiblePlayer;

        [Header("Звуки.")]

        private SoundsEnum m_Jump = SoundsEnum.Jump;
        private SoundsEnum m_Die = SoundsEnum.Die;



        private void Awake()
        {
            m_AutoPlayerInputActions = new AutoPlayerInputActions();

            m_Rigidbody = GetComponent<Rigidbody>();

            m_ViewController = GetComponent<ViewController>();

            m_DestructiblePlayer = GetComponent<DestructiblePlayer>();

            m_GroundChecking = GetComponentInChildren<GroundCheck>();

            m_Animator = GetComponentInChildren<Animator>();

            m_PlayerWalkingSpeed = m_UnitAsset.moveWalkingSpeed;

            m_PlayerRunningSpeed = m_UnitAsset.moveRunningSpeed;

            m_JumpHeight = m_UnitAsset.jumpHeight;

            m_JumpStartEvent.AddListener(JumpControlStart);
            m_GroundChecking.m_JumpFinish.AddListener(JumpControlFinish);

            m_DestructiblePlayer.EventOnDeath.AddListener(DeathEvent);
        }

        private void Update()
        {
            //Если игра на паузе, игнорим все
            if (Time.timeScale == 0f)
            {
                return;
            }

            if (m_Animator.GetCurrentAnimatorStateInfo(0).IsName("FightHandLeft") ||
                m_Animator.GetCurrentAnimatorStateInfo(0).IsName("FightHandRight") ||
                m_Animator.GetCurrentAnimatorStateInfo(0).IsName("FightKick"))
            {
                m_SpeedLRVvod = 0f;
                m_SpeedUDVvod = 0f;
                m_RunVvod = 0f;
            }
            else
            {
                //левоПраво
                m_SpeedLRVvod = m_AutoPlayerInputActions.Keyboard.MoveLeftRight.ReadValue<float>();

                //вверхВниз
                m_SpeedUDVvod = m_AutoPlayerInputActions.Keyboard.MoveUpDown.ReadValue<float>();

                //Бег
                m_RunVvod = m_AutoPlayerInputActions.Keyboard.MoveRun.ReadValue<float>();
            }
            //прыжок
            isCorrectGrounded = m_GroundChecking.m_IsGroundedPublic;
            /*Для Новой системы ввода (New Input System) правильный подход для одиночных действий
             * (прыжок, выстрел, удар) — использовать свойство .triggered вместо ReadValue<float>().*/
            if (m_AutoPlayerInputActions.Keyboard.MoveJump.triggered)
            {
                m_JumpStartEvent.Invoke();
                m_Jump.Play();
            }

            //Боевка.
            if (m_AutoPlayerInputActions.Keyboard.FightHandLeft.triggered == true)
            {
                m_FightHandLeftVvod.Invoke();

            }
            if (m_AutoPlayerInputActions.Keyboard.FightHandRight.triggered == true)
            {
                m_FightHandRightVvod.Invoke();
            }
            if (m_AutoPlayerInputActions.Keyboard.FightKick.triggered == true)
            {
                m_FightKickVvod.Invoke();
            }
            //Прочее
            if (m_AutoPlayerInputActions.Keyboard.Action.triggered == true)
            {
                m_ActionVvod.Invoke();
            }
            if (m_AutoPlayerInputActions.Keyboard.Dance.triggered == true)
            {
                m_DanceVvod.Invoke();
            }

        }

        private void FixedUpdate()
        {
            PlayerControl();
        }

        private void OnDestroy()
        {
            m_JumpStartEvent.RemoveListener(JumpControlStart);
            m_GroundChecking.m_JumpFinish.RemoveListener(JumpControlFinish);
            m_DestructiblePlayer.EventOnDeath.RemoveListener(DeathEvent);
        }

        /// <summary>
        /// Отключаем управление
        /// </summary>
        private void OnDisable()
        {
            m_AutoPlayerInputActions.Disable();
        }

        /// <summary>
        /// Bлючаем управление
        /// </summary>
        private void OnEnable()
        {
            m_AutoPlayerInputActions.Enable();
        }
        /// <summary>
        /// Отключаем движение при атаке.
        /// </summary>
        private void PlayerControl()
        {
            Vector3 moveDirection = new Vector3();
            if (m_ViewController.CurrentDirection == m_Direction.Right)
            {
                //Вектор направления движения.Переменные m_SpeedUDVvod и m_SpeedLRVvod перенес вверх в Update.
                moveDirection = new Vector3(-m_SpeedUDVvod, 0f, m_SpeedLRVvod);
            }

            if (m_ViewController.CurrentDirection == m_Direction.Left)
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
            Vector3 translation;
            //Применяем движение.
            if (m_RunVvod > 0)
            {
                translation = moveDirection * m_PlayerRunningSpeed * Time.fixedDeltaTime;
                gameObject.transform.Translate(translation);
            }
            else
            {
                translation = moveDirection * m_PlayerWalkingSpeed * Time.fixedDeltaTime;
                gameObject.transform.Translate(translation);
            }

            if (m_ViewController != null)
            {
                m_ViewController.CheckRotation(m_SpeedLRVvod);
            }
        }
        private void JumpControlStart()
        {
            //прыжок
            if (isCorrectGrounded == true)
            {
                // Сбрасываем текущую вертикальную скорость падения/движения по Y перед толчком,
                // чтобы прыжок всегда был стабильным и одинаковым по высоте
                m_Rigidbody.linearVelocity =
                    new Vector3(m_Rigidbody.linearVelocity.x, 0f, m_Rigidbody.linearVelocity.z);
                m_Rigidbody.AddForce(Vector3.up * m_JumpHeight * m_Rigidbody.mass, ForceMode.Impulse);
                if (m_ViewController.CurrentDirection == m_Direction.Right && m_SpeedLRVvod > 0)
                {
                    m_Rigidbody.AddForce(Vector3.right * (m_JumpHeight / 1.5f) * m_Rigidbody.mass, ForceMode.Impulse);
                }
                if (m_ViewController.CurrentDirection == m_Direction.Left && m_SpeedLRVvod < 0)
                {
                    m_Rigidbody.AddForce(Vector3.left * (m_JumpHeight / 1.5f) * m_Rigidbody.mass, ForceMode.Impulse);
                }
                if (m_RunVvod == 0)//TODO: Распрыжка
                {
                    m_PlayerWalkingSpeed = 1;
                    m_PlayerRunningSpeed = 1;
                }
            }
        }
        private void JumpControlFinish()
        {
            m_PlayerWalkingSpeed = m_UnitAsset.moveWalkingSpeed;
            m_PlayerRunningSpeed = m_UnitAsset.moveRunningSpeed;
        }
        private bool isDead = false;
        private void DeathEvent()
        {
            if(isDead == true)
            {
                return;
            }

            isDead = true;
            OnDisable();
            m_Die.Play();
            StartCoroutine(DeathPauseRoutine());
        }
        private IEnumerator DeathPauseRoutine()
        {
            yield return new WaitForSeconds(2.0f);
            PauseManager.Instance.PauseGame();
        }
    }
}
