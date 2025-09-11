using System;

public interface ICurrencyService
{
    int Coins { get; }
    int PremiumCurrency { get; }
    event Action<int> OnCoinsChanged;
    event Action<int> OnPremiumCurrencyChanged;
    
    void AddCoins(int amount);
    bool SpendCoins(int amount);
    void AddPremiumCurrency(int amount);
    bool SpendPremiumCurrency(int amount);
    void ResetCurrencies();
}
