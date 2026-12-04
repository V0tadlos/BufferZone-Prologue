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

        [Header("Скорость атаки. float")]
        public float attackSpeed = 2;
        [Header("УронЛевойРукой. int")]
        public int damageLeftHand = 1;
        [Header("УронПравойРукой. int")]
        public int damageRightHand = 1;
        [Header("УронНогой. int")]
        public int damageLeg = 1;




        [Header("Скорость хождения. float")]
        public float moveWalkingSpeed = 1;

        [Header("Скорость бега. float")]
        public float moveRunningSpeed = 1;
        [Header("Высота прыжка. float")]
        public float jumpHeight = 1;
    }
}

