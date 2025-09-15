using UnityEngine;
using Zenject;
using UnityEngine.UI;
using System.Collections.Generic;
using DG.Tweening;

public class MenuUIController : MonoBehaviour
{
    [Header("Main Menu")]
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _shopButton;
    [SerializeField] private Button _profileButton;
    [SerializeField] private Button _quitButton;

    [Header("Level Selection")]
    [SerializeField] private GameObject _levelSelectionPanel;
    [SerializeField] private Transform _levelButtonContainer;
    [SerializeField] private GameObject _levelButtonPrefab;
    [SerializeField] private Button _backButton;

    [Header("Settings")]
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private Toggle _vibrationToggle;

    [Header("Shop")]
    [SerializeField] private GameObject _shopPanel;

    [Header("Profile")]
    [SerializeField] private GameObject _profilePanel;

    private IMenuNavigationService _menuNavigation;
    private IProgressService _progressService;
    private ICurrencyService _currencyService;

    private Dictionary<MenuState, GameObject> _panels;
    private List<LevelButton> _levelButtons = new List<LevelButton>();

    [Inject]
    public void Construct(IMenuNavigationService menuNavigation, IProgressService progressService, ICurrencyService currencyService)
    {
        _menuNavigation = menuNavigation;
        _progressService = progressService;
        _currencyService = currencyService;
    }

    private void Start()
    {
        InitializePanels();
        SetupEventListeners();
        CreateLevelButtons();

        _menuNavigation.ShowMainMenu();
    }

    private void InitializePanels()
    {
        _panels = new Dictionary<MenuState, GameObject>
        {
            { MenuState.MainMenu, _mainMenuPanel },
            { MenuState.LevelSelection, _levelSelectionPanel },
            { MenuState.Settings, _settingsPanel },
            { MenuState.Shop, _shopPanel },
            { MenuState.Profile, _profilePanel }
        };

        // Скрываем все панели initially
        foreach (var panel in _panels.Values)
            if (panel != null) 
                panel.SetActive(false);
    }

    private void SetupEventListeners()
    {
        // Кнопки главного меню
        if (_playButton != null)
            _playButton.onClick.AddListener(() => _menuNavigation.OnPlayButtonClicked());

        if (_settingsButton != null)
            _settingsButton.onClick.AddListener(() => _menuNavigation.OnSettingsButtonClicked());

        if (_shopButton != null)
            _shopButton.onClick.AddListener(() => _menuNavigation.OnShopButtonClicked());

        if (_profileButton != null)
            _profileButton.onClick.AddListener(() => _menuNavigation.OnProfileButtonClicked());

        if (_quitButton != null)
            _quitButton.onClick.AddListener(() => _menuNavigation.OnQuitButtonClicked());

        if (_backButton != null)
            _backButton.onClick.AddListener(() => _menuNavigation.OnBackButtonClicked());

        // Слайдеры настроек
        if (_musicSlider != null)
            _musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);

        if (_sfxSlider != null)
            _sfxSlider.onValueChanged.AddListener(OnSfxVolumeChanged);

        if (_vibrationToggle != null)
            _vibrationToggle.onValueChanged.AddListener(OnVibrationChanged);

        // Подписываемся на изменения состояния меню
        _menuNavigation.OnMenuStateChanged += OnMenuStateChanged;
    }

    private void CreateLevelButtons()
    {
        if (_levelButtonContainer == null || _levelButtonPrefab == null)
            return;

        // Очищаем существующие кнопки
        foreach (Transform child in _levelButtonContainer)
            Destroy(child.gameObject);

        _levelButtons.Clear();

        // Создаем кнопки для каждого уровня
        for (int i = 1; i <= 20; i++) // Предполагаем 20 уровней
        {
            var levelButtonObj = Instantiate(_levelButtonPrefab, _levelButtonContainer);
            var levelButton = levelButtonObj.GetComponent<LevelButton>();

            if (levelButton != null)
            {
                levelButton.Initialize(i, _progressService, _menuNavigation.StartLevel);
                _levelButtons.Add(levelButton);
            }
        }
    }

    private void OnMenuStateChanged(MenuState state)
    {
        // Скрываем все панели
        foreach (var panel in _panels.Values)
            if (panel != null)
                panel.SetActive(false);

        // Показываем активную панель
        if (_panels.TryGetValue(state, out var activePanel) && activePanel != null)
        {
            activePanel.SetActive(true);
            PlayPanelAnimation(activePanel);
        }

        // Обновляем состояние кнопок уровней
        if (state == MenuState.LevelSelection)
            UpdateLevelButtons();
    }

    private void UpdateLevelButtons()
    {
        foreach (var levelButton in _levelButtons)
            levelButton.UpdateState();
    }

    private void PlayPanelAnimation(GameObject panel)
    {
        panel.transform.localScale = Vector3.zero;
        panel.transform.DOScale(Vector3.one, 0.3f)
            .SetEase(Ease.OutBack);
    }

    private void OnMusicVolumeChanged(float volume)
    {
        // Здесь логика изменения громкости музыки
        Debug.Log($"Music volume changed: {volume}");
    }

    private void OnSfxVolumeChanged(float volume)
    {
        // Здесь логика изменения громкости звуков
        Debug.Log($"SFX volume changed: {volume}");
    }

    private void OnVibrationChanged(bool enabled)
    {
        // Здесь логика вибрации
        Debug.Log($"Vibration: {enabled}");
    }

    private void OnDestroy()
    {
        // Отписываемся от событий
        if (_menuNavigation != null)
            _menuNavigation.OnMenuStateChanged -= OnMenuStateChanged;
    }
}