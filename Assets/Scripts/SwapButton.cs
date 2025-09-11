using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SwapButton : MonoBehaviour
{
    [SerializeField] private Button _swapButton;
    [SerializeField] private TextMeshProUGUI _swapText;
    [SerializeField] private bool _isPassengerSwap = true;

    private ISwapService _swapService;
    private IGameStateService _gameStateService;

    [Inject]
    public void Construct(ISwapService swapService, IGameStateService gameStateService)
    {
        _swapService = swapService;
        _gameStateService = gameStateService;
    }

    private void Start()
    {
        _swapButton.onClick.AddListener(OnSwapButtonClick);
        UpdateButtonState();
    }

    private void OnDestroy()
    {
        _swapButton.onClick.RemoveListener(OnSwapButtonClick);
    }

    private void OnSwapButtonClick()
    {
        if (_isPassengerSwap)
        {
            // Режим выбора пассажиров для замены
            StartPassengerSelection();
        }
        else
        {
            // Режим выбора кресел для замены
            StartChairSelection();
        }
    }

    private void StartPassengerSelection()
    {
        Debug.Log("Выберите первого пассажира для замены");
        // Здесь логика выбора пассажиров
    }

    private void StartChairSelection()
    {
        Debug.Log("Выберите первое кресло для замены");
        // Здесь логика выбора кресел
    }

    private void UpdateButtonState()
    {
        bool canUse = _swapService.CanSwap &&
                     (_gameStateService.IsState(GameState.Gameplay) ||
                      _gameStateService.IsState(GameState.Paused));

        _swapButton.interactable = canUse;
        _swapText.text = _isPassengerSwap ? "Смена пассажиров" : "Смена кресел";
    }

    private void OnGameStateChanged(GameState oldState, GameState newState)
    {
        UpdateButtonState();
    }

    private void OnEnable()
    {
        if (_gameStateService != null)
        {
            _gameStateService.OnStateChanged += OnGameStateChanged;
        }
    }

    private void OnDisable()
    {
        if (_gameStateService != null)
        {
            _gameStateService.OnStateChanged -= OnGameStateChanged;
        }
    }
}