using AbstractCode;
using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using static AbstractCode.ViewControllerAbstract;


namespace BufferZonePrologue
{
    /// <summary>
    /// Код для взаимодействия с аниматором персонажа.
    /// </summary>
    public class PlayerAnimatorController : MonoBehaviour
    {
        private static class AnimStringsHash
        {
            //Ходим.
            public static readonly int hash_IsWalkForward = Animator.StringToHash("IsWalkForward");
            public static readonly int hash_IsWalkUpRight = Animator.StringToHash("IsWalkUpRight");
            public static readonly int hash_IsWalkDownRight = Animator.StringToHash("IsWalkDownRight");
            public static readonly int hash_IsWalkUpLeft = Animator.StringToHash("IsWalkUpLeft");
            public static readonly int hash_IsWalkDownLeft = Animator.StringToHash("IsWalkDownLeft");

            //Прыгаем.
            public static readonly int hash_IsJump = Animator.StringToHash("IsJump");

            //Бежим.
            public static readonly int hash_IsRun = Animator.StringToHash("IsRun");

            //Боевка.
            public static readonly int hash_FightHandLeft = Animator.StringToHash("FightHandLeft");
            public static readonly int hash_FightHandRight = Animator.StringToHash("FightHandRight");
            public static readonly int hash_FightKick = Animator.StringToHash("FightKick");
        }
        [Header("PlayerAnimatorController.")]

        private readonly int[] m_Hashes = new int[]
        {
            AnimStringsHash.hash_IsWalkForward,
            AnimStringsHash.hash_IsWalkUpRight,
            AnimStringsHash.hash_IsWalkDownRight,
            AnimStringsHash.hash_IsWalkUpLeft,
            AnimStringsHash.hash_IsWalkDownLeft,
        };
        //Аниматор персонажа.
        private Animator m_Animator;

        //Скрипт управления персонажем.
        private PlayerInputAction m_PlayerInputAction;

        //Флаг движения.
        //private bool IsMoving;

        //Контроллер взгляда
        private ViewController m_ViewController;

        //Проверка земли
        private GroundCheck m_GroundChecking;

        private void Awake()
        {
            m_Animator = GetComponent<Animator>();
            m_PlayerInputAction = GetComponent<PlayerInputAction>();
            m_ViewController = GetComponent<ViewController>();
            m_GroundChecking = GetComponentInChildren<GroundCheck>();

            m_PlayerInputAction.m_JumpStartEvent.AddListener(PlayerJumpAnimationStart);
            m_GroundChecking.m_JumpFinish.AddListener(PlayerJumpAnimationFinish);

            m_PlayerInputAction.m_FightHandLeftVvod.AddListener(FightHandLeft);
            m_PlayerInputAction.m_FightHandRightVvod.AddListener(FightHandRight);
            m_PlayerInputAction.m_FightKickVvod.AddListener(FightKick);
        }

        private void Update()
        {
            float m_SpeedLRVvod = m_PlayerInputAction.SpeedLRVvod;
            float m_SpeedUDVvod = m_PlayerInputAction.SpeedUDVvod;
            float m_RunVvod = m_PlayerInputAction.RunVvod;

            // Берем актуальный enum направления из нашего скрипта
            m_Direction currentDir = m_ViewController.CurrentDirection;

            //Кусок старого свича.
            /*IsMoving = false;
            m_Animator.SetBool("IsWalkForward", IsMoving);
            m_Animator.SetBool("IsWalkUpRight", IsMoving);
            m_Animator.SetBool("IsWalkUpLeft", IsMoving);
            m_Animator.SetBool("IsWalkDownRight", IsMoving);
            m_Animator.SetBool("IsWalkDownLeft", IsMoving);*/
            PlayerAnimation(m_SpeedLRVvod, m_SpeedUDVvod, currentDir, m_RunVvod);
        }

        private void OnDestroy()
        {
            m_PlayerInputAction.m_JumpStartEvent.RemoveListener(PlayerJumpAnimationStart);
            m_GroundChecking.m_JumpFinish.RemoveListener(PlayerJumpAnimationFinish);

            m_PlayerInputAction.m_FightHandLeftVvod.RemoveListener(FightHandLeft);
            m_PlayerInputAction.m_FightHandRightVvod.RemoveListener(FightHandRight);
            m_PlayerInputAction.m_FightKickVvod.RemoveListener(FightKick);
        }
        private void PlayerAnimation(float SpeedLRVvod, float SpeedUDVvod, m_Direction currentDir, float RunVvod)
        {
            // Новый свич, гугл подсказал.
            int activeHash = (SpeedLRVvod, SpeedUDVvod, currentDir) switch
            {

                // Движение строго по горизонтали (или по диагонали в сторону взгляда)
                (not 0, _, _) => AnimStringsHash.hash_IsWalkForward,

                // Движение строго вверх/вниз при взгляде вправо
                (0, > 0, m_Direction.Right) => AnimStringsHash.hash_IsWalkUpRight,
                (0, < 0, m_Direction.Right) => AnimStringsHash.hash_IsWalkDownRight,

                // Движение строго вверх/вниз при взгляде влево
                (0, > 0, m_Direction.Left) => AnimStringsHash.hash_IsWalkUpLeft,
                (0, < 0, m_Direction.Left) => AnimStringsHash.hash_IsWalkDownLeft,

                // Если персонаж стоит на месте
                _                          => 0
            };

            //Бег — флаг поверх ходьбы
            bool isRunning = RunVvod > 0 && activeHash != 0;
            m_Animator.SetBool(AnimStringsHash.hash_IsRun, isRunning);

            // Обновляем флаг движения
            //IsMoving = targetAnimation != null;

            // Обновляем все параметры аниматора
            ResetAllAnimation(activeHash);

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

        private void PlayerJumpAnimationStart()
        {
            m_Animator.SetBool(AnimStringsHash.hash_IsJump, true);
        }
        private void PlayerJumpAnimationFinish()
        {
            m_Animator.SetBool(AnimStringsHash.hash_IsJump, false);
        }

        // Обновляем все параметры аниматора
        private void ResetAllAnimation(int activeHash)
        {
            for (int i = 0; i < m_Hashes.Length; i++)
            {
                int hash = m_Hashes[i];
                if (hash == AnimStringsHash.hash_IsRun) continue;
                // Если мы просто ИДЕМ или СТОИМ: включаем только одну нужную анимацию, остальные гасим
                m_Animator.SetBool(hash, hash == activeHash);
            }
        }

        private void FightHandLeft()
        {
            //Боевка
            
            m_Animator.SetTrigger(AnimStringsHash.hash_FightHandLeft);
        }
        private void FightHandRight()
        {
            //Боевка
            
            m_Animator.SetTrigger(AnimStringsHash.hash_FightHandRight);
        }
        private void FightKick()
        {
            //Боевка
            
            m_Animator.SetTrigger(AnimStringsHash.hash_FightKick);
        }
    }
}
