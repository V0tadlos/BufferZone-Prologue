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
        [Header("PlayerAnimatorController.")]

        private readonly int[] m_Hashes = new int[]
        {
            EnemyAnimStringsHash.hash_IsWalkForward,
            EnemyAnimStringsHash.hash_IsWalkUpRight,
            EnemyAnimStringsHash.hash_IsWalkDownRight,
            EnemyAnimStringsHash.hash_IsWalkUpLeft,
            EnemyAnimStringsHash.hash_IsWalkDownLeft,
        };

        //Аниматор.
        private Animator m_Animator;

        //Дестракабл.
        private DestructibleEnemy1 m_DestructibleEnemy;

        //Флаг смерти.
        private bool IsDeath = false;

        //Проверка точки игрока
        private FindAttackPointPositionAbstract m_FindAttackPoint;

        private void Awake()
        {
            m_Animator = GetComponent<Animator>();
            m_DestructibleEnemy = GetComponent<DestructibleEnemy1>();
            m_FindAttackPoint = GetComponent<FindAttackPointPositionAbstract>();

            m_DestructibleEnemy.EventOnDeath.AddListener(DeathAnimation);
            m_DestructibleEnemy.EventOnDamage.AddListener(DamageAnimation);
            m_FindAttackPoint.MyPointFind.AddListener(WalkingAnimationOn);
            m_FindAttackPoint.MyPointLose.AddListener(WalkingAnimationOff);
            m_FindAttackPoint.ReadyToAtack.AddListener(WalkingAnimationOff);
        }
        private void OnDestroy()
        {
            m_DestructibleEnemy.EventOnDeath.RemoveListener(DeathAnimation);
            m_DestructibleEnemy.EventOnDamage.RemoveListener(DamageAnimation);
            m_FindAttackPoint.MyPointFind.RemoveListener(WalkingAnimationOn);
            m_FindAttackPoint.MyPointLose.RemoveListener(WalkingAnimationOff);
            m_FindAttackPoint.ReadyToAtack.RemoveListener(WalkingAnimationOff);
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
        private void DeathAnimation()
        {
            if (IsDeath == true)
            {
                return;
            } 
            
            IsDeath = true;
            //Сбрасываем триггер урона, если он успел сработать в этом же кадре
            m_Animator.ResetTrigger(EnemyAnimStringsHash.hash_Damage);

            m_Animator.SetBool(EnemyAnimStringsHash.hash_Death, true);
        }
    }
}
