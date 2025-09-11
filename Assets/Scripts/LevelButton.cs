using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
// Компонент для кнопки уровня
public class LevelButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private GameObject _lockedIcon;
    [SerializeField] private GameObject _completedIcon;
    [SerializeField] private GameObject _perfectIcon;
    [SerializeField] private TextMeshProUGUI _starsText;

    private int _levelId;
    private IProgressService _progressService;
    private Action<int> _onLevelSelected;

    public void Initialize(int levelId, IProgressService progressService, Action<int> onLevelSelected)
    {
        _levelId = levelId;
        _progressService = progressService;
        _onLevelSelected = onLevelSelected;

        if (_button != null)
        {
            _button.onClick.AddListener(OnButtonClicked);
        }

        UpdateState();
    }

    public void UpdateState()
    {
        if (_levelText != null)
        {
            _levelText.text = _levelId.ToString();
        }

        bool isUnlocked = _progressService.IsLevelUnlocked(_levelId);
        var record = _progressService.GetLevelRecord(_levelId);

        // Обновляем визуальное состояние
        if (_lockedIcon != null) _lockedIcon.SetActive(!isUnlocked);
        if (_completedIcon != null) _completedIcon.SetActive(record.IsCompleted);
        if (_perfectIcon != null) _perfectIcon.SetActive(record.IsPerfectlyCompleted);

        if (_starsText != null)
        {
            _starsText.text = record.IsCompleted ? $"★{record.BestStars}" : "";
        }

        if (_button != null)
        {
            _button.interactable = isUnlocked;
        }
    }

    private void OnButtonClicked()
    {
        _onLevelSelected?.Invoke(_levelId);
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }
    }
}