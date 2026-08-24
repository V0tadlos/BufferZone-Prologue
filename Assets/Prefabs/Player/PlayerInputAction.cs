using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace BufferZone
{
    public class PlayerInputAction : MonoBehaviour
    {
        [Header("DestructibleAbstract.")]
        AutoPlayerInputActions m_PlayerInputActions;//Скрипт управления

        private void Awake()
        {
            m_PlayerInputActions = new AutoPlayerInputActions();
        }



        /// <summary>
        /// Отключаем управление
        /// </summary>
        private void OnDisable()
        {
            m_PlayerInputActions.Disable();
        }
        /// <summary>
        /// Bлючаем управление
        /// </summary>
        private void OnEnable()
        {
            m_PlayerInputActions.Enable();
        }

        private void Update()
        {
            Move();
        }

        private void Move()
        {
            float dir;

            dir = m_PlayerInputActions.Keyboard.Move.ReadValue<float>();
            gameObject.transform.Translate(new Vector3((dir/100), 0, 0));//x,y,z
        }
    }

}
