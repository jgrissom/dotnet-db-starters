public static class Playlist
{
    public static double MinutesPerSong(double minutes, int songs)
    {
        return minutes / songs;
    }

    public static bool FillsTheHour(double minutes)
    {
        return minutes >= 60;
    }
}
