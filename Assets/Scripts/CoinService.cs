using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CoinService : ICoinService, IInitializable, IDisposable
{
    public event Action<Vector3, int> OnCoinCollected;

    private readonly ICurrencyService _currencyService;
    private readonly DiContainer _container;

    private const int CoinValue = 5;

    public CoinService(ICurrencyService currencyService, DiContainer container)
    {
        _currencyService = currencyService;
        _container = container;
    }

    public void Initialize() { }

    public void Dispose()
    {
        Cleanup();
    }

    public void RegisterCoin(GameObject coinObject, Vector3 worldPosition)
    {
        // Добавляем компонент для обработки сбора монеток
        var coinComponent = coinObject.AddComponent<CoinComponent>();
        coinComponent.Initialize(this, worldPosition);
    }

    public void CollectCoin(Vector3 position)
    {
        // Визуальные эффекты
        PlayCollectionEffects(position);

        // Награда игроку
        _currencyService.AddCoins(CoinValue);

        // Уведомляем UI и другие системы
        OnCoinCollected?.Invoke(position, CoinValue);

        Debug.Log($"Монетка собрана! +{CoinValue} монет");
    }

    private void PlayCollectionEffects(Vector3 position)
    {
        // Создаем эффекты сбора (можно вынести в отдельный сервис эффектов)
        CreateSparkleEffect(position);
        CreateFloatingText(position, $"+{CoinValue}");
    }

    private void CreateSparkleEffect(Vector3 position)
    {
        var effect = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        effect.transform.position = position + Vector3.up * 0.5f;
        effect.transform.localScale = Vector3.one * 0.3f;
        effect.GetComponent<Renderer>().material.color = Color.yellow;

        effect.transform.DOScale(Vector3.zero, 0.5f)
            .SetEase(Ease.OutBack)
            .OnComplete(() => GameObject.Destroy(effect));
    }

    private void CreateFloatingText(Vector3 position, string text)
    {
        // Здесь будет создание плавающего текста
        // Можно использовать TextMeshPro или другой подход
    }

    public void Cleanup()
    {
        var coins = GameObject.FindObjectsOfType<CoinComponent>();

        foreach (var coin in coins)
            if (coin != null)
                GameObject.Destroy(coin.gameObject);
    }
}