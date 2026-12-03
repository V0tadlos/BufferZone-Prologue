using UnityEngine;
using AbstractCode;

namespace BufferZonePrologue
{
    public class ResolutionController : SingletonAbstract<ResolutionController>
    {
        private void Start()
        {
            OptionsSettings.Instance.OnResolutionChanged.AddListener(ApplyResolution);

            // применяем разрешение настарте
            ApplyResolution();
        }

        private void OnDestroy()
        {
            OptionsSettings.Instance.OnResolutionChanged.RemoveListener(ApplyResolution);
        }

        private void ApplyResolution()
        {
            int index = OptionsSettings.Instance.ResolutionValue;

            switch (index)
            {
                case 0:
                    Screen.SetResolution(1920, 1080, Screen.fullScreen);
                    break;
                case 1:
                    Screen.SetResolution(1280, 720, Screen.fullScreen);
                    break;
                case 2:
                    Screen.SetResolution(1024, 768, Screen.fullScreen);
                    break;
                default:
                    Debug.LogWarning($"Неизвестный индекс разрешения: {index}");
                    break;
            }
        }
    }
}

