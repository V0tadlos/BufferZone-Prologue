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
        private static class PlayerAnimStringsHash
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

            //Прочее
            public static readonly int hash_Death = Animator.StringToHash("IsDeath");
            public static readonly int hash_Damage = Animator.StringToHash("IsDamage");
            public static readonly int hash_Dance = Animator.StringToHash("IsDance");
        }
        [Header("PlayerAnimatorController.")]

        private readonly int[] m_Hashes = new int[]
        {
            PlayerAnimStringsHash.hash_IsWalkForward,
            PlayerAnimStringsHash.hash_IsWalkUpRight,
            PlayerAnimStringsHash.hash_IsWalkDownRight,
            PlayerAnimStringsHash.hash_IsWalkUpLeft,
            PlayerAnimStringsHash.hash_IsWalkDownLeft,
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

        //Дестракабл игрока
        private DestructiblePlayer m_DestructiblePlayer;

        //Флаг смерти игрока.
        private bool IsDeath = false;

        [Header("Хитбоксы конечностей")]
        [SerializeField] private HitBoxColliderPlayer m_RightHandHitBox;
        [SerializeField] private HitBoxColliderPlayer m_LeftHandHitBox;
        [SerializeField] private HitBoxColliderPlayer m_LegHitBox;


        private void Awake()
        {
            m_Animator = GetComponent<Animator>();
            m_PlayerInputAction = GetComponent<PlayerInputAction>();
            m_ViewController = GetComponent<ViewController>();
            m_GroundChecking = GetComponentInChildren<GroundCheck>();
            m_DestructiblePlayer = GetComponentInChildren<DestructiblePlayer>();

            m_PlayerInputAction.m_JumpStartEvent.AddListener(PlayerJumpAnimationStart);
            m_GroundChecking.m_JumpFinish.AddListener(PlayerJumpAnimationFinish);

            m_PlayerInputAction.m_FightHandLeftVvod.AddListener(FightHandLeftAnimation);
            m_PlayerInputAction.m_FightHandRightVvod.AddListener(FightHandRightAnimation);
            m_PlayerInputAction.m_FightKickVvod.AddListener(FightKickAnimation);

            m_PlayerInputAction.m_DanceVvod.AddListener(DanceAnimation);
            m_DestructiblePlayer.EventOnDeath.AddListener(DeathAnimation);
            m_DestructiblePlayer.EventOnDamage.AddListener(DamageAnimation);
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

            m_PlayerInputAction.m_FightHandLeftVvod.RemoveListener(FightHandLeftAnimation);
            m_PlayerInputAction.m_FightHandRightVvod.RemoveListener(FightHandRightAnimation);
            m_PlayerInputAction.m_FightKickVvod.RemoveListener(FightKickAnimation);

            m_PlayerInputAction.m_DanceVvod.RemoveListener(DanceAnimation);
            m_DestructiblePlayer.EventOnDeath.RemoveListener(DeathAnimation);
            m_DestructiblePlayer.EventOnDamage.RemoveListener(DamageAnimation);

        }
        private void PlayerAnimation(float SpeedLRVvod, float SpeedUDVvod, m_Direction currentDir, float RunVvod)
        {
            // Новый свич, гугл подсказал.
            int activeHash = (SpeedLRVvod, SpeedUDVvod, currentDir) switch
            {

                // Движение строго по горизонтали (или по диагонали в сторону взгляда)
                (not 0, _, _) => PlayerAnimStringsHash.hash_IsWalkForward,

                // Движение строго вверх/вниз при взгляде вправо
                (0, > 0, m_Direction.Right) => PlayerAnimStringsHash.hash_IsWalkUpRight,
                (0, < 0, m_Direction.Right) => PlayerAnimStringsHash.hash_IsWalkDownRight,

                // Движение строго вверх/вниз при взгляде влево
                (0, > 0, m_Direction.Left) => PlayerAnimStringsHash.hash_IsWalkUpLeft,
                (0, < 0, m_Direction.Left) => PlayerAnimStringsHash.hash_IsWalkDownLeft,

                // Если персонаж стоит на месте
                _                          => 0
            };

            //Бег — флаг поверх ходьбы
            bool isRunning = RunVvod > 0 && activeHash != 0;
            m_Animator.SetBool(PlayerAnimStringsHash.hash_IsRun, isRunning);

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
            m_Animator.SetBool(PlayerAnimStringsHash.hash_IsJump, true);
        }
        private void PlayerJumpAnimationFinish()
        {
            m_Animator.SetBool(PlayerAnimStringsHash.hash_IsJump, false);
        }

        // Обновляем все параметры аниматора
        private void ResetAllAnimation(int activeHash)
        {
            for (int i = 0; i < m_Hashes.Length; i++)
            {
                int hash = m_Hashes[i];
                if (hash == PlayerAnimStringsHash.hash_IsRun) continue;
                // Если мы просто ИДЕМ или СТОИМ: включаем только одну нужную анимацию, остальные гасим
                m_Animator.SetBool(hash, hash == activeHash);
            }
        }

        private void FightHandLeftAnimation()
        {
            
            m_Animator.SetTrigger(PlayerAnimStringsHash.hash_FightHandLeft);
            m_LeftHandHitBox.StartAttackHitBox();
        }
        private void FightHandRightAnimation()
        {
            
            m_Animator.SetTrigger(PlayerAnimStringsHash.hash_FightHandRight);
            m_RightHandHitBox.StartAttackHitBox();
        }
        private void FightKickAnimation()
        {
            
            m_Animator.SetTrigger(PlayerAnimStringsHash.hash_FightKick);
            m_LegHitBox.StartAttackHitBox();
        }
        private void DanceAnimation()
        {
            m_Animator.SetTrigger(PlayerAnimStringsHash.hash_Dance);
        }
        private void DamageAnimation()
        {
            if (IsDeath == true)
            {
                return;
            }
                m_Animator.SetTrigger(PlayerAnimStringsHash.hash_Damage);
            m_LegHitBox.CancelAttackHitBox();
            m_RightHandHitBox.CancelAttackHitBox();
            m_LeftHandHitBox.CancelAttackHitBox();
        }
        private void DeathAnimation()
        {
            if(IsDeath == true)
            {
                return;
            }
            
            IsDeath = true;
            m_Animator.SetBool(PlayerAnimStringsHash.hash_Death, true);
            m_LegHitBox.CancelAttackHitBox();
            m_RightHandHitBox.CancelAttackHitBox();
            m_LeftHandHitBox.CancelAttackHitBox();
        }
    }
}
