using System;
namespace Composition
{
public class Account
{
    public int Index { get; init; }
    public float Balance { get; init; }
    public string Currency { get; init; }


    public Account(int index, float balance, string currency)
    {
        Index = index;
        Balance = balance;
        Currency = currency;
    }
    
        public override string ToString()
    {
        return $"Индекс: {Index}, Баланс: {Balance}, Валюта: {Currency}";      
    }

}
}