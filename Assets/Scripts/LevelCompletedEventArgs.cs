public class LevelCompletedEventArgs : System.EventArgs
{
    public int LevelIndex { get; set; }
    public int Stars { get; set; }
    public int Score { get; set; }
}