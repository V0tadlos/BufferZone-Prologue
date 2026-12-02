using UnityEngine;
using BufferZonePrologue;


namespace AbstractCode
{
    // Не можем добавить два компонента
    [DisallowMultipleComponent]
    //<T> : MonoBehaviour where T : MonoBehaviour = тип Инстанс не определен
    public abstract class SingletonAbstract<T> : MonoBehaviour where T : MonoBehaviour
    {
        [Header("SingletonAbstract")]
        [Header("Обьект не уничтожается при загрузках.")]
        [SerializeField] protected bool m_DoNotDestroyOnLoad;

        public static T Instance { get; private set; }

        protected virtual void Awake()
        {
            if (Instance != null)
            {
                Debug.LogWarning("MonoSingleton: уже есть такой Instance = " + typeof(T).Name);
                Destroy(this);
                return;
            }

            Instance = this as T;

            if (m_DoNotDestroyOnLoad)
            {
                DontDestroyOnLoad(gameObject);
            }
        }
    }
}
