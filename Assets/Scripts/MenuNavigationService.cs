using UnityEngine;
using System;

public class MenuNavigationService : IMenuNavigationService
{
    public event Action<MenuState> OnMenuStateChanged;

    private MenuState _currentState = MenuState.MainMenu;

    public void ShowMainMenu()
    {
        SetState(MenuState.MainMenu);
    }

    public void StartLevel(int levelIndex)
    {
        Debug.Log($"Starting level: {levelIndex}");
        // Здесь логика запуска уровня
    }

    public void OnPlayButtonClicked()
    {
        SetState(MenuState.LevelSelection);
    }

    public void OnSettingsButtonClicked()
    {
        SetState(MenuState.Settings);
    }

    public void OnShopButtonClicked()
    {
        SetState(MenuState.Shop);
    }

    public void OnProfileButtonClicked()
    {
        SetState(MenuState.Profile);
    }

    public void OnLeaderboardButtonClicked()
    {
        SetState(MenuState.Leaderboard);
    }

    public void OnQuitButtonClicked()
    {
        Debug.Log("Quit button clicked");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

    public void OnBackButtonClicked()
    {
        // Логика возврата назад
        if (_currentState != MenuState.MainMenu)
        {
            SetState(MenuState.MainMenu);
        }
    }

    private void SetState(MenuState newState)
    {
        if (_currentState == newState) 
            return;

        _currentState = newState;
        OnMenuStateChanged?.Invoke(newState);
    }
}