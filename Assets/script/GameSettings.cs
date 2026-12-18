public static class GameSettings
{
    public static int nbVoies = 4;          // 3 ou 4, réglé dans le menu
    public static float volume = 0.8f;
    public static SongData chanson;         // choisie dans le menu

    public static float[] PositionsVoies() =>
        nbVoies == 3 ? new[] { -2f, 0f, 2f } : new[] { -3f, -1f, 1f, 3f };
}