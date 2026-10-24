using UnityEngine;
using System;

namespace AbstractCode
{
    public class TimerAbstract 
    {
        /// <summary>
        /// ТАймер для всяких нужд.
        /// </summary>
        /// <param name="time">Время, которое нужно засечь</param>
        /// <returns></returns>
        public float Timer(float time)
        {
            //m_TimeSpawnDelay = m_Timer.Timer(m_TimeSpawnDelay); пользоваться так.
            if (time > 0)
            {
                time -= Time.deltaTime;
            } else
            {
                time = 0;
            }
            return time;
        }
    }
}

