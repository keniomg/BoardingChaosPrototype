using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CurrencyService : ICurrencyService, IInitializable
{
    private const string CoinsKey = "player_coins";
    private const string PreminumCurrencyKey = "player_premium_currency";

    public int Coins { get; private set; }
    public int PremiumCurrency { get; private set; }

    public event Action<int> OnCoinsChanged;
    public event Action<int> OnPremiumCurrencyChanged;

    public void Initialize()
    {
        LoadCurrencies();
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) 
            return;

        Coins += amount;
        SaveCurrencies();
        OnCoinsChanged?.Invoke(Coins);

        Debug.Log($"+{amount} монет. Всего: {Coins}");
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0 || Coins < amount) 
            return false;

        Coins -= amount;
        SaveCurrencies();
        OnCoinsChanged?.Invoke(Coins);

        Debug.Log($"-{amount} монет. Осталось: {Coins}");
        
        return true;
    }

    public void AddPremiumCurrency(int amount)
    {
        if (amount <= 0) 
            return;

        PremiumCurrency += amount;
        SaveCurrencies();
        OnPremiumCurrencyChanged?.Invoke(PremiumCurrency);

        Debug.Log($"+{amount} премиум валюты. Всего: {PremiumCurrency}");
    }

    public bool SpendPremiumCurrency(int amount)
    {
        if (amount <= 0 || PremiumCurrency < amount) 
            return false;

        PremiumCurrency -= amount;
        SaveCurrencies();
        OnPremiumCurrencyChanged?.Invoke(PremiumCurrency);

        Debug.Log($"-{amount} премиум валюты. Осталось: {PremiumCurrency}");
        
        return true;
    }

    public void ResetCurrencies()
    {
        Coins = 0;
        PremiumCurrency = 0;
        SaveCurrencies();

        OnCoinsChanged?.Invoke(0);
        OnPremiumCurrencyChanged?.Invoke(0);
    }

    private void LoadCurrencies()
    {
        Coins = PlayerPrefs.GetInt(CoinsKey, 100); // Стартовые 100 монет
        PremiumCurrency = PlayerPrefs.GetInt(PreminumCurrencyKey, 0);

        Debug.Log($"Загружены валюты: {Coins} монет, {PremiumCurrency} премиум");
    }

    private void SaveCurrencies()
    {
        PlayerPrefs.SetInt(CoinsKey, Coins);
        PlayerPrefs.SetInt(PreminumCurrencyKey, PremiumCurrency);
        PlayerPrefs.Save();
    }
}