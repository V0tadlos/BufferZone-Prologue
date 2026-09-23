using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.Events;

namespace BufferZone
{
    public class PlayerInputAction : MonoBehaviour
    {
        [Header("PlayerInputActions.")]
        AutoPlayerInputActions m_PlayerInputActions;//Скрипт управления
        

        private void Awake()
        {
            m_PlayerInputActions = new AutoPlayerInputActions();


            //TODO: Можно ли реализовать это через подписки или тоько апдейт

            //InputAction LR; - вставить над авэйком
            //MoveLeftRight(InputAction.CallbackContext context) - вставить в метод ниже
            //LR = m_PlayerInputActions.Keyboard.MoveLeftRight; - оставить тут
            //LR.performed += MoveLeftRight; - оставить тут

            /*private void OnDestroy()
            {
                LR.performed -= MoveLeftRight;
            }*/                                 //- в самый низ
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
            MoveLeftRight();
            MoveUpDown();
            MoveJump();
        }

        private void MoveLeftRight()
        {
            float speed;

            speed = m_PlayerInputActions.Keyboard.MoveLeftRight.ReadValue<float>();
            gameObject.transform.Translate(new Vector3((speed / 100), 0, 0));//x,y,z
        }
        private void MoveUpDown()
        {
            float speed;

            speed = m_PlayerInputActions.Keyboard.MoveUpDown.ReadValue<float>();
            gameObject.transform.Translate(new Vector3(0, 0, (speed / 100)));//x,y,z
        }
        private void MoveJump()
        {

            float jumpHeight;

            jumpHeight = m_PlayerInputActions.Keyboard.MoveJump.ReadValue<float>();
            gameObject.transform.Translate(new Vector3(0, (jumpHeight / 10), 0));//x,y,z
        }
        
    }

}
