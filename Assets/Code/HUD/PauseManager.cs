using UnityEngine;
using AbstractCode;

namespace BufferZonePrologue
{
    public class PauseManager : SingletonAbstract<PauseManager>
    {
        [Header("PauseManager.")]
        //[Header("Панель меню паузы")]
        //[SerializeField] private GameObject m_PausePanel;
        private bool m_IsPaused = false;

        private void Start()
        {
            // При запуске сцены выключаем на всякий
            ResumeGame();
        }

        private void Update()
        {
            // клавиша Escape 
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (m_IsPaused == true)
                {
                    ResumeGame();
                }else
                {
                    PauseGame();
                }
            }
        }

        // Ставим паузу
        public void PauseGame()
        {
            m_IsPaused = true;

            //Останавливаем игровое время (физику, анимации, WaitForSeconds)
            Time.timeScale = 0f;

            //Ставим на паузу все звуки в игре
            //AudioListener.pause = true;

            //Показываем панель паузы, если она назначена
            //if (m_PausePanel != null)
                //m_PausePanel.SetActive(true);

            //Показываем курсор мыши 
            //Cursor.lockState = CursorLockMode.None;
            //Cursor.visible = true;
        }

        //Убираем паузу
        public void ResumeGame()
        {
            m_IsPaused = false;

            Time.timeScale = 1f;

            //AudioListener.pause = false;

            //if (m_PausePanel != null)
               // m_PausePanel.SetActive(false);

            // Cursor.lockState = CursorLockMode.Locked;
            // Cursor.visible = false;
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }
}

