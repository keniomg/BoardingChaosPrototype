using DG.Tweening;
using UnityEngine;
using System.Threading.Tasks;

public class CarView : MonoBehaviour
{
    [SerializeField] private Renderer _carRenderer;
    [SerializeField] private Material[] _carMaterials;

    private Tween _moveTween;

    public void Initialize(PassengerType type, Vector3 position)
    {
        transform.position = position;
        UpdateVisual(type);
    }

    public void UpdateVisual(PassengerType type)
    {
        if (_carRenderer != null && _carMaterials.Length > (int)type)
        {
            _carRenderer.material = _carMaterials[(int)type];
        }
    }

    public async Task MoveToPosition(Vector3 targetPosition)
    {
        _moveTween?.Kill();

        var completionSource = new TaskCompletionSource<bool>();

        _moveTween = transform.DOMove(targetPosition, 0.5f)
            .SetEase(Ease.OutSine)
            .OnComplete(() => completionSource.SetResult(true))
            .OnKill(() => completionSource.SetResult(false));

        await completionSource.Task;
    }

    public async Task DriveAway()
    {
        _moveTween?.Kill();

        var completionSource = new TaskCompletionSource<bool>();
        var targetPosition = transform.position + Vector3.right * 10f;

        _moveTween = transform.DOMove(targetPosition, 2.0f)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() => completionSource.SetResult(true))
            .OnKill(() => completionSource.SetResult(false));

        await completionSource.Task;
        Dispose();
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