using AbstractCode;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BufferZonePrologue
{
    public class ScenesLoader : SingletonAbstract <ScenesLoader>
    {
        private new void Awake()
        {
            base.Awake();
            m_DoNotDestroyOnLoad = true;
        }

        public void NewGame()
        {
            SceneManager.LoadScene(1);
        }
        public void BackToMainMenu()
        {
            SceneManager.LoadScene(0);
        }
        public void StartLevel2()
        {
            SceneManager.LoadScene(2);
        }
        public void Quit()
        {
            Application.Quit();
        }


    }
}
