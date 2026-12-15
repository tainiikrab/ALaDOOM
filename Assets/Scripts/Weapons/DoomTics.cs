namespace ALaDoom.Weapons
{
    public static class DoomTics
    {
        public const float PerSecond = 35f;

        public static float ToSeconds(int tics) => tics / PerSecond;
    }
}
