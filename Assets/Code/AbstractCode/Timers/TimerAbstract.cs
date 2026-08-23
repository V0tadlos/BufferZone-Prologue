using UnityEngine;
using System;

namespace AbstractCode
{
    public class TimerAbstract 
    {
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

