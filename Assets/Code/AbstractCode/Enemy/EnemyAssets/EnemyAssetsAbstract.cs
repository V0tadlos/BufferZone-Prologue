using UnityEngine;

namespace AbstractCode
{
    
        
    /// <summary>
    /// Настройки врагов СкриптаблОбджект.
    /// </summary>
    [CreateAssetMenu]
        
    public sealed class EnemyAssetsAbstract : ScriptableObject
    {
        [Header("EnemyAssetsAbstract.")]

        [Header("Объект игнорирует повреждения.")]
        public bool indestructible;

        [Header("Жизни.")]
        public int hitPoints = 1;

        [Header("Броня.")]
        public int armor = 0;

        [Header("Очки за убийство.")]
        public int score = 1;

        [Header("Урон.")]
        public int damage = 1;




        [Header("Скорость хождения.")]
        public float moveWalkingSpeed = 1;

        [Header("Скорость бега.")]
        public float moveRunningSpeed = 1;
    }
}

