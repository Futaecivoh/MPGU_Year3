using System;
namespace Composition
{
public class Client
    {
        public string Name { get; init; }
        public int Passport { get; init; }
        public float CreditRating { get; init; }
        public int Accounts { get; init; }

        public Client(string name, int passport, float creditRating, int accounts)
        {
            Name = name;
            Passport = passport;
            CreditRating = creditRating;
            Accounts = accounts;
        }

        public override string ToString()
        {
            return $"Имя: {Name}, Паспорт: {Passport}, Кредитный рейтинг: {CreditRating}, Счета: {Accounts}";
        }
    }

}
