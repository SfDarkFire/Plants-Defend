using UnityEngine;

namespace Daybreak
{
    public enum Difficulty { Normal, Increased, Hard, HardMod }

    public static class GameDifficulty
    {
        public const string Key="Daybreak.Difficulty";
        public static Difficulty Selected => (Difficulty)Mathf.Clamp(PlayerPrefs.GetInt(Key,0),0,3);

        public static void Save(Difficulty value)
        {
            PlayerPrefs.SetInt(Key,(int)value);
            PlayerPrefs.Save();
        }

        public static string Name(Difficulty value) => value switch
        {
            Difficulty.Increased => "Повышенная",
            Difficulty.Hard => "Сложная",
            Difficulty.HardMod => "Hard Mod",
            _ => "Обычная"
        };

        public static int Percent(Difficulty value) => value switch
        {
            Difficulty.Increased => 125,
            Difficulty.Hard => 150,
            Difficulty.HardMod => 200,
            _ => 100
        };
    }
}
