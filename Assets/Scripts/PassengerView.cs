using DG.Tweening;
using System.Threading.Tasks;
using UnityEngine;

public class PassengerView : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Material[] _passengerMaterials;

    private Tween _moveTween;

    public void Initialize(PassengerType type, Vector3 position)
    {
        transform.position = position;
        UpdateVisual(type);
    }

    public void UpdateVisual(PassengerType type)
    {
        if (_renderer != null && _passengerMaterials.Length > (int)type)
        {
            _renderer.material = _passengerMaterials[(int)type];
        }
    }

    public async Task MoveToPoint(Vector3 target)
    {
        _moveTween?.Kill();

        var completionSource = new TaskCompletionSource<bool>();

        _moveTween = transform.DOMove(target, 0.3f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => completionSource.SetResult(true))
            .OnKill(() => completionSource.SetResult(false));

        await completionSource.Task;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Dispose()
    {
        _moveTween?.Kill();
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        _moveTween?.Kill();
    }
}