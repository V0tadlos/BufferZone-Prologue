using UnityEngine;

namespace AbstractCode
{
    /// <summary>
    /// Настройки юнита СкриптаблОбджект.
    /// </summary>
    [CreateAssetMenu]
        
    public sealed class UnitAsset : ScriptableObject
    {
        [Header("UnitAsset.")]

        [Header("Объект игнорирует повреждения. bool")]
        public bool indestructible;

        [Header("Хитпоинты. int")]
        public int hitPoints = 1;

        [Header("Броня. int")]
        public int armor = 0;

        [Header("Очки за убийство. int")]
        public int score = 1;

        [Header("Урон. int")]
        public int damage = 1;




        [Header("Скорость хождения. float")]
        public float moveWalkingSpeed = 1;

        [Header("Скорость бега. float")]
        public float moveRunningSpeed = 1;
        [Header("Высота прыжка. float")]
        public float jumpHeight = 1;
    }
}

