using DG.Tweening;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

public class ChairView : MonoBehaviour
{
    [SerializeField] private Renderer _chairRenderer;
    [SerializeField] private Transform _passengerSpot;
    [SerializeField] private Material _staticMaterial;
    [SerializeField] private Material _dynamicMaterial;

    private Tween _moveTween;
    private PassengerView _currentPassengerView;
    private GameObject _highlight;

    public void Initialize(Vector3 position, bool isStatic)
    {
        transform.position = position;
        UpdateVisual(isStatic);
    }

    public void UpdateVisual(bool isStatic)
    {
        if (_chairRenderer != null)
            _chairRenderer.material = isStatic ? _staticMaterial : _dynamicMaterial;
    }

    public void PlacePassenger(PassengerView passengerView)
    {
        if (_currentPassengerView != null)
            return;

        _currentPassengerView = passengerView;
        passengerView.transform.SetParent(_passengerSpot);
        passengerView.transform.localPosition = Vector3.zero;
    }

    public void RemovePassenger()
    {
        _currentPassengerView = null;
    }

    public void Highlight()
    {
        if (_highlight != null)
        {
            _highlight.SetActive(true);
        }
        else
        {
            _highlight = GameObject.CreatePrimitive(PrimitiveType.Quad);
            var renderer = _highlight.GetComponent<Renderer>();
            renderer.material.color = new Color(0, 1, 0, 0.3f);
        }

        _highlight.transform.position = transform.position + Vector3.up * 0.1f;
        _highlight.transform.rotation = Quaternion.Euler(90, 0, 0);
        _highlight.transform.localScale = Vector3.one * 0.8f;
    }

    public void Unhighlight()
    {
        _highlight.SetActive(false);
    }

    public async Task MoveTo(Vector3 newPosition)
    {
        _moveTween?.Kill();

        var completionSource = new TaskCompletionSource<bool>();

        _moveTween = transform.DOMove(newPosition, 0.5f)
            .SetEase(Ease.OutBack)
            .OnComplete(() => completionSource.SetResult(true))
            .OnKill(() => completionSource.SetResult(false));

        await completionSource.Task;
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
