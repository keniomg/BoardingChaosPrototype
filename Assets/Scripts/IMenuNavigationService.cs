public interface IMenuNavigationService
{
    event System.Action<MenuState> OnMenuStateChanged;

    void ShowMainMenu();
    void StartLevel(int levelIndex);
    void OnPlayButtonClicked();
    void OnSettingsButtonClicked();
    void OnShopButtonClicked();
    void OnProfileButtonClicked();
    void OnQuitButtonClicked();
    void OnBackButtonClicked();
    void OnLeaderboardButtonClicked();
}
