using UnityEngine;


namespace BufferZonePrologue
{
    public enum SoundsEnum
    {
        MenuMusic = 0,
        LevelMusic1 = 1,
        LevelMusic2 = 2,
        ButtonClick = 3,
        HandHit = 4,
        LegHit = 5,
        Jump = 6,
        Die = 7
    }
    public static class SoundExtensions
    {
        public static void Play(this SoundsEnum sound)
        {
            SoundPlayer.Instance.Play(sound);
        }
    }

}

