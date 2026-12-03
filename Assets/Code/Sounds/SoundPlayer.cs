using AbstractCode;
using Unity.VisualScripting;
using UnityEngine;

namespace BufferZonePrologue
{
    [RequireComponent(typeof(AudioSource))]

    public class SoundPlayer : SingletonAbstract<SoundPlayer>
    {
        [Header("SoundPlayer.")]
        [SerializeField] private SoundsScriptableObject m_Sounds ;
        [SerializeField] private AudioClip m_BGM;

        [Header("АудиоСорсМузыка.")]
        [SerializeField] private AudioSource m_MusicSource;
        [Header("АудиоСорсЗвуки.")]
        [SerializeField] private AudioSource m_SoundsSource;


        private new void Awake()
        {
            base.Awake();
            // если это второй SoundPlayer со сцены уровня
            if (Instance != this)
            {
                // передаем новый трек главному синглтону и включаем его
                if (m_BGM != null && Instance.m_MusicSource.clip != m_BGM)
                {
                    Instance.m_MusicSource.clip = m_BGM;
                    Instance.m_MusicSource.loop = true;
                    Instance.m_MusicSource.Play();
                }
                return; 
            }
            //код для SoundPlayer с главного меню.
            m_MusicSource.clip = m_BGM;
            m_MusicSource.loop = true;
            m_MusicSource.Play();
        }
        private void Start()
        {
            //начальная громкость музыки
            UpdateMusicVolume();
            OptionsSettings.Instance.OnMusicChanged.AddListener(UpdateMusicVolume);
        }

        private void OnDestroy()
        {
            OptionsSettings.Instance.OnMusicChanged.RemoveListener(UpdateMusicVolume);
        }

        private void UpdateMusicVolume()
        {
            //условие ? если_да : если_нет
            //громкость музыки из опций.
            float musicVolume = OptionsSettings.Instance != null ? OptionsSettings.Instance.MusicValue : 0.5f;
            m_MusicSource.volume = musicVolume;
        }
        public void Play(SoundsEnum sound)
        {
            //условие ? если_да : если_нет
            //громкость звуков из опций.
            float soundsVolume = OptionsSettings.Instance != null ? OptionsSettings.Instance.SoundsValue : 0.5f;
            m_SoundsSource.PlayOneShot(m_Sounds[sound], soundsVolume);
        }

    }
}
