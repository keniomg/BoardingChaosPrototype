using UnityEngine;
using Zenject;

public class GameInputHandler : MonoBehaviour
{
    private IInputService _inputService;
    private ILevelService _levelService;
    private IChairMovementService _chairMovementService;
    private IGridService _gridService;
    private Camera _mainCamera;

    private Chair _selectedChair;

    [Inject]
    public void Construct(IInputService inputService,
                         ILevelService levelService,
                         IChairMovementService chairMovementService,
                         IGridService gridService)
    {
        _inputService = inputService;
        _levelService = levelService;
        _chairMovementService = chairMovementService;
        _gridService = gridService;
    }

    private void Awake()
    {
        _mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        _inputService.OnPrimaryAction += OnPrimaryAction;
        _inputService.OnCancel += OnCancelAction;
    }

    private void OnDisable()
    {
        _inputService.OnPrimaryAction -= OnPrimaryAction;
        _inputService.OnCancel -= OnCancelAction;
    }

    private void OnPrimaryAction()
    {
        if (_levelService.CanInteract() == false)
            return;

        HandleSelection(_inputService.MousePosition);
    }

    private void OnCancelAction()
    {
        DeselectChair();
    }

    private void HandleSelection(Vector2 screenPosition)
    {
        var ray = _mainCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out var hit, Mathf.Infinity))
        {
            var chairView = hit.collider.GetComponent<ChairView>();

            if (chairView != null)
            {
                Chair chair = _levelService.GetChairByView(chairView);

                if (chair != null)
                {
                    HandleChairSelection(chair);

                    return;
                }
            }

            if (_selectedChair != null)
            {
                HandleMoveSelection(hit.point);
            }
        }
    }

    private void HandleChairSelection(Chair chair)
    {
        if (_selectedChair == chair)
        {
            DeselectChair();
        }
        else
        {
            SelectChair(chair);
        }
    }

    private async void HandleMoveSelection(Vector3 worldPosition)
    {
        var gridPos = _gridService.WorldToGridPosition(worldPosition);

        if (_chairMovementService.CanMoveChair(_selectedChair, gridPos))
        {
            await _levelService.TryProcessChairMovement(_selectedChair, gridPos);
            DeselectChair();
        }
    }

    private void SelectChair(Chair chair)
    {
        DeselectChair();
        _selectedChair = chair;
        _levelService.OnChairSelected(chair);
    }

    private void DeselectChair()
    {
        if (_selectedChair != null)
        {
            _levelService.OnChairDeselected();
            _selectedChair = null;
        }
    }

    public void EnableGameplayInput()
    {
        _inputService.SwitchContext(InputContext.Gameplay);
    }

    public void EnableUIInput()
    {
        _inputService.SwitchContext(InputContext.UI);
    }

    public void EnableMenuInput()
    {
        _inputService.SwitchContext(InputContext.Menu);
    }
}