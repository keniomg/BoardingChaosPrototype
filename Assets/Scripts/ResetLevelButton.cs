using UnityEngine;
using Zenject;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class ResetLevelButton : MonoBehaviour
{
    [SerializeField] private Button _resetButton;
    [SerializeField] private TextMeshProUGUI _buttonText;

    private IGameStateService _gameStateService;

    [Inject]
    public void Construct(IGameStateService gameStateService)
    {
        _gameStateService = gameStateService;
    }

    private void Start()
    {
        if (_resetButton != null)
            _resetButton.onClick.AddListener(ResetLevel);

        UpdateButtonState();
    }

    private void OnDestroy()
    {
        if (_resetButton != null)
            _resetButton.onClick.RemoveListener(ResetLevel);
    }

    private void ResetLevel()
    {
        _gameStateService.RestartLevel();
        PlayButtonAnimation();
    }

    private void UpdateButtonState()
    {
        bool canReset = _gameStateService.IsState(GameState.Gameplay) ||
                       _gameStateService.IsState(GameState.Paused);

        if (_resetButton != null)
            _resetButton.interactable = canReset;
    }

    private void PlayButtonAnimation()
    {
        if (_resetButton != null)
        {
            _resetButton.transform.DOKill();
            _resetButton.transform.localScale = Vector3.one;
            _resetButton.transform.DOPunchScale(Vector3.one * 0.2f, 0.3f);
        }
    }

    private void OnGameStateChanged(GameState oldState, GameState newState)
    {
        UpdateButtonState();
    }

    private void OnEnable()
    {
        if (_gameStateService != null)
            _gameStateService.OnStateChanged += OnGameStateChanged;
    }

    private void OnDisable()
    {
        if (_gameStateService != null)
            _gameStateService.OnStateChanged -= OnGameStateChanged;
    }
}