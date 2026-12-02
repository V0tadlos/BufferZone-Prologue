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
        private Timerok m_Timer = new Timerok();

        protected void Start()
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
        protected void SpawnObjectOnSpawnPoint(GameObject spawnObject, Transform spawnPoint)
        {
            //spawnPoint.parent возвращает компонент Transform родительского объекта
            //Если точка спавна лежит в самом корне сцены (не вложена ни в какой другой объект)
            //, то spawnPoint.parent вернет null.
            //Для метода Instantiate(spawnObject, null) это абсолютно нормальная ситуация
            //— он просто создаст объект в корне сцены без всяких ошибок.
            GameObject m_SpawnObject = Instantiate(spawnObject, spawnPoint.parent);
            m_SpawnObject.transform.position = new Vector3(spawnPoint.position.x,
                                                            spawnPoint.position.y,
                                                                spawnPoint.position.z);

            m_SpawnObject.transform.position = spawnPoint.position;
            Destroy(spawnPoint.gameObject);
        }
    }
}
