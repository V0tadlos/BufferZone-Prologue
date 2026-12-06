using UnityEngine;
using AbstractCode;

namespace BufferZonePrologue
{
    public class EnemyAnimatorController : MonoBehaviour
    {
        private static class EnemyAnimStringsHash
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
        [Header("EnemyAnimatorController.")]

        /*private readonly int[] m_Hashes = new int[]
        {
            EnemyAnimStringsHash.hash_IsWalkForward,
            EnemyAnimStringsHash.hash_IsWalkUpRight,
            EnemyAnimStringsHash.hash_IsWalkDownRight,
            EnemyAnimStringsHash.hash_IsWalkUpLeft,
            EnemyAnimStringsHash.hash_IsWalkDownLeft,
        };*/

        //Аниматор.
        private Animator m_Animator;

        //Дестракабл.
        private DestructibleEnemy1 m_DestructibleEnemy;

        //Флаг смерти.
        private bool IsDeath = false;

        //Проверка точки игрока
        private FindAttackPointPositionAbstract m_FindAttackPoint;

        // атак контроллер
        private EnemyAttackControllerAbstract m_EnemyAttackController;
        [Header("Хитбоксы конечностей")]
        [SerializeField] private HitBoxColliderEnemy1 m_RightHandHitBox;
        [SerializeField] private HitBoxColliderEnemy1 m_LeftHandHitBox;
        [SerializeField] private HitBoxColliderEnemy1 m_LegHitBox;

        private void Awake()
        {
            m_Animator = GetComponent<Animator>();
            m_DestructibleEnemy = GetComponent<DestructibleEnemy1>();
            m_FindAttackPoint = GetComponent<FindAttackPointPositionAbstract>();
            m_EnemyAttackController = GetComponent<EnemyAttackControllerAbstract>();

            m_DestructibleEnemy.EventOnDeath.AddListener(DeathAnimation);
            m_DestructibleEnemy.EventOnDamage.AddListener(DamageAnimation);
            m_FindAttackPoint.MyPointFind.AddListener(WalkingAnimationOn);
            m_FindAttackPoint.MyPointLose.AddListener(WalkingAnimationOff);
            m_FindAttackPoint.ReadyToAtack.AddListener(WalkingAnimationOff);
            m_EnemyAttackController.m_Attack.AddListener(FightAnimation);
        }
        private void OnDestroy()
        {
            m_DestructibleEnemy.EventOnDeath.RemoveListener(DeathAnimation);
            m_DestructibleEnemy.EventOnDamage.RemoveListener(DamageAnimation);
            m_FindAttackPoint.MyPointFind.RemoveListener(WalkingAnimationOn);
            m_FindAttackPoint.MyPointLose.RemoveListener(WalkingAnimationOff);
            m_FindAttackPoint.ReadyToAtack.RemoveListener(WalkingAnimationOff);
            m_EnemyAttackController.m_Attack.RemoveListener(FightAnimation);
        }

        private void DamageAnimation()
        {
            if (IsDeath == true)
            {
                return;
            }
            m_Animator.SetTrigger(EnemyAnimStringsHash.hash_Damage);
        }
        private void WalkingAnimationOn()
        {
            if (IsDeath == true)
            {
                return;
            }
            m_Animator.SetBool(EnemyAnimStringsHash.hash_IsWalkForward,true);
        }
        private void WalkingAnimationOff()
        {
            if (IsDeath == true)
            {
                return;
            }
            m_Animator.SetBool(EnemyAnimStringsHash.hash_IsWalkForward,false);
        }

        private void FightAnimation()
        {
            if (IsDeath == true)
            {
                return;
            }else
            {
                //верхняя граница(3) не включается, т.е. не выпадет
                int index = Random.Range(0, 3);
                switch (index)
                {
                    case 0:
                        m_Animator.SetTrigger(EnemyAnimStringsHash.hash_FightHandLeft);
                        m_LeftHandHitBox.StartAttackHitBox();
                        break;
                    case 1:
                        m_Animator.SetTrigger(EnemyAnimStringsHash.hash_FightHandRight);
                        m_RightHandHitBox.StartAttackHitBox();
                        break;
                    case 2:
                        m_Animator.SetTrigger(EnemyAnimStringsHash.hash_FightKick);
                        m_LegHitBox.StartAttackHitBox();
                        break;

                    default:
                        index = 0;
                        break;
                }
            }
        }

        private void DeathAnimation()
        {
            if (IsDeath == true)
            {
                return;
            } 
            
            IsDeath = true;
            //Сбрасываем триггеры урона ударов
            m_Animator.ResetTrigger(EnemyAnimStringsHash.hash_Damage);
            m_Animator.ResetTrigger(EnemyAnimStringsHash.hash_FightHandLeft);
            m_Animator.ResetTrigger(EnemyAnimStringsHash.hash_FightHandRight);
            m_Animator.ResetTrigger(EnemyAnimStringsHash.hash_FightKick);

            //Выключаем движение
            m_Animator.SetBool(EnemyAnimStringsHash.hash_IsWalkForward, false);

            //Запускаем смерть
            m_Animator.SetBool(EnemyAnimStringsHash.hash_Death, true);
        }
    }
}
