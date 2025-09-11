public interface IUIService
{
    void UpdateScore(int score);
    void UpdateMoves(int moves);
    void UpdateCoins(int coins);
    void UpdatePremiumCurrency(int premium);
    void ShowLevelComplete(int score, int stars, int coinsEarned);
    void ShowLevelFailed();
    void ShowMessage(string message, float duration = 2f);
}
