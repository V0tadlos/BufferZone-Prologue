using AbstractCode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


namespace BufferZonePrologue
{
    /// <summary>
    /// Скрипт держит настройки опций из главного меню.
    /// </summary>
    public class OptionsSettings : SingletonAbstract<OptionsSettings>
    {
        [Header("OptionsSettings")]

        [Header("Дропдаун разрешения экрана.")]
        [SerializeField] private Dropdown m_DropdownResolution;

        [Header("Слайдер громкости музыки.")]
        [SerializeField] private Slider m_MusicSlider;

        [Header("Слайдер громкости звуков.")]
        [SerializeField] private Slider m_SoundsSlider;

        [Header("Разрешение значение.")]
        private  int m_ResolutionValue;
        public int ResolutionValue => m_ResolutionValue;

        [Header("Музыка значение.")]
        private  float m_MusicValue;
        public float MusicValue => m_MusicValue;

        [Header("Звуки значение.")]
        private float m_SoundsValue;
        public float SoundsValue => m_SoundsValue;

        [Header("События")]
        public UnityEvent OnResolutionChanged = new UnityEvent();
        public UnityEvent OnMusicChanged = new UnityEvent();
        public UnityEvent OnSoundsChanged = new UnityEvent();


        private new void Awake()
        {
            base.Awake();
            m_MusicValue = m_MusicSlider.value;
            //onValueChanged — это событие (event) в UI-компонентах Unity,
            //которое автоматически срабатывает каждый раз, когда пользователь
            //меняет значение этого элемента.
            m_MusicSlider.onValueChanged.AddListener(MusicChanged);

            m_SoundsValue = m_SoundsSlider.value;
            m_SoundsSlider.onValueChanged.AddListener(SoundsChanged);

            m_ResolutionValue = m_DropdownResolution.value;
            m_DropdownResolution.onValueChanged.AddListener(ResolutionChanged);
        }

        private void OnDestroy()
        {
            m_MusicSlider.onValueChanged.RemoveListener(MusicChanged);
            m_SoundsSlider.onValueChanged.RemoveListener(SoundsChanged);
            m_DropdownResolution.onValueChanged.RemoveListener(ResolutionChanged);
        }

        private void MusicChanged(float value)
        {
            m_MusicValue = value;
            print($"m_MusicValue =  " + m_MusicValue);
            OnMusicChanged?.Invoke();
        }

        private void SoundsChanged(float value)
        {
            m_SoundsValue = value;
            print($"m_SoundsValue =  " + m_SoundsValue);
            OnSoundsChanged?.Invoke();
        }
        private void ResolutionChanged(int value)
        {
            m_ResolutionValue = value;
            print($"m_ResolutionValue =  " + m_ResolutionValue);
            OnResolutionChanged?.Invoke();
        }
    }
}
