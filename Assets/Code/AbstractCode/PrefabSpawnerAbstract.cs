using UnityEngine;

namespace AbstractCode
{

    /// <summary>
    /// Код создает игровой обьект m_Prefab в точке m_PrefabSpawnPoint
    /// через m_TimeSpawnDelay секунд.
    /// </summary>

    public abstract class PrefabSpawnerAbstract : MonoBehaviour
    {
        [Header("Prefab Spawner Abstract Class.")]

        [Header("Точка спавна префаба.")]
        [SerializeField] private Transform m_PrefabSpawnPoint;

        [Header("Префаб, который спавним.")]
        [SerializeField] private GameObject m_Prefab;

        [Header("Задержка спавна.")]
        [SerializeField] private float m_TimeSpawnDelay;
        private TimerAbstract m_Timer = new TimerAbstract();

        private void Start()
        {

        }

        protected void Update()
        {
            m_TimeSpawnDelay = m_Timer.Timer(m_TimeSpawnDelay);
            if (m_TimeSpawnDelay == 0)
            {
                SpawnObjectOnSpawnPoint(m_Prefab, m_PrefabSpawnPoint);
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Спавнит обьект в точке спавна.
        /// </summary>
        /// <param name="spawnObject">Обьект,который спавним.</param>
        /// <param name="spawnPoint">Точка, где спавним.</param>
        private void SpawnObjectOnSpawnPoint(GameObject spawnObject, Transform spawnPoint)
        {
            GameObject m_SpawnObject = Instantiate(spawnObject, spawnPoint);
            m_SpawnObject.transform.position = new Vector3(spawnPoint.position.x,
                                                            spawnPoint.position.y,
                                                                spawnPoint.position.z);
            m_SpawnObject.transform.parent = null;
            Destroy(spawnPoint.gameObject);
        }
    }
}
