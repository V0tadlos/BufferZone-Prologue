using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using AbstractCode;

namespace BufferZonePrologue
{
    public class PlayerInputAction : MonoBehaviour
    {
        [Header("PlayerInputActions.")]
        AutoPlayerInputActions m_PlayerInputActions;//Скрипт управления

        [SerializeField] private UnitAsset m_UnitAsset;
        private float m_PlayerWalkingSpeed;
        //TODO: Нереализован бег персонажа, скорость которого берем из UnitAsset
        private float m_PlayerRunningSpeed;
        private void Awake()
        {
            m_PlayerWalkingSpeed = m_UnitAsset.moveWalkingSpeed;
            m_PlayerRunningSpeed = m_UnitAsset.moveRunningSpeed;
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
            PlayerControl();
        }

        private void PlayerControl()
        {
            float speed;

            //левоПраво
            speed = m_PlayerInputActions.Keyboard.MoveLeftRight.ReadValue<float>();
            gameObject.transform.Translate(new Vector3((speed/100) * m_PlayerWalkingSpeed, 0, 0));//x,y,z
            //вверхВниз
            speed = m_PlayerInputActions.Keyboard.MoveUpDown.ReadValue<float>();
            gameObject.transform.Translate(new Vector3(0, 0, (speed / 100) * m_PlayerWalkingSpeed));//x,y,z
            //прыжок
            float jumpHeight;

            jumpHeight = m_PlayerInputActions.Keyboard.MoveJump.ReadValue<float>();
            gameObject.transform.Translate(new Vector3(0, (jumpHeight / 10), 0));//x,y,z
        }
    }

}
