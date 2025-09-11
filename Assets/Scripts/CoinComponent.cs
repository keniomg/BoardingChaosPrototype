using DG.Tweening;
using UnityEngine;

public class CoinComponent : MonoBehaviour
{
    private ICoinService _coinService;
    private Vector3 _worldPosition;
    private bool _isCollected = false;

    public void Initialize(ICoinService coinService, Vector3 worldPosition)
    {
        _coinService = coinService;
        _worldPosition = worldPosition;

        transform.DORotate(new Vector3(0, 360, 0), 2f, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_isCollected) return;

        if (other.TryGetComponent(out Passenger passenger))
            Collect();
    }

    private void Collect()
    {
        _isCollected = true;

        transform.DOScale(Vector3.zero, 0.3f)
            .SetEase(Ease.OutBack)
            .OnComplete(() =>
            {
                _coinService.CollectCoin(_worldPosition);
                GameObject.Destroy(gameObject);
            });
    }
}
