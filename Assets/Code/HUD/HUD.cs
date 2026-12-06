using UnityEngine;
using AbstractCode;
using UnityEngine.UI;

namespace BufferZonePrologue
{
    public class HUD : SingletonAbstract<HUD>
    {
        [Header("Текст хитпоинтов из HUD.")]


        [SerializeField] private Text m_HitPointsText; 
        
        //TODO: только для сдачи, потом удалить вместе с коллайдерами 
           // из префаба Level1v2                                     
        [Header("Текст задания 1 из HUD.")]
        public Text m_Zad1Text;
        [Header("Текст задания 2 из HUD.")]
        public Text m_Zad2Text;
        [Header("Текст задания 3 из HUD.")]
        public Text m_Zad3Text;
        [Header("Текст задания 4 из HUD.")]
        public Text m_Zad4Text;
        [Header("Текст задания 5 из HUD.")]
        public Text m_Zad5Text;


        private DestructiblePlayer m_DestructiblePlayer;

        private new void Awake()
        {
            base.Awake();
        }
        private void Start()
        {
            //m_DestructiblePlayer = FindAnyObjectByType<DestructiblePlayer>();

            if (m_DestructiblePlayer != null)
            {
                m_DestructiblePlayer.EventOnDamage.AddListener(UpdateHitPointsText);
                m_DestructiblePlayer.EventAddHitPoints.AddListener(UpdateHitPointsText);
                m_DestructiblePlayer.EventOnDeath.AddListener(UpdateHitPointsText);
                UpdateHitPointsText();
            }
        }

        private void OnDestroy()
        {
            m_DestructiblePlayer.EventOnDamage.RemoveListener(UpdateHitPointsText);
            m_DestructiblePlayer.EventAddHitPoints.RemoveListener(UpdateHitPointsText);
            m_DestructiblePlayer.EventOnDeath.RemoveListener(UpdateHitPointsText);
        }

        private void UpdateHitPointsText()
        {
            m_HitPointsText.text = m_DestructiblePlayer.HitPoints.ToString();
        }

        //Метод регистрации игрока, для обхода поиска его в старте.
        //Такие методы вызывать только в старте.
        //Вызов метода смотри в DestructiblePlayer
        public void Register_m_DestructiblePlayer(DestructiblePlayer destructiblePlayer)
        {
            m_DestructiblePlayer = destructiblePlayer;
            m_DestructiblePlayer.EventOnDamage.AddListener(UpdateHitPointsText);
            m_DestructiblePlayer.EventAddHitPoints.AddListener(UpdateHitPointsText);
            m_DestructiblePlayer.EventOnDeath.AddListener(UpdateHitPointsText);
            UpdateHitPointsText();
        }
    }
}
