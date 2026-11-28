using System;

namespace DeliveryApp;

class CashPayment : IPayment
{
    public string Name => "готівкою";

    public void Pay(decimal amount) =>
        Console.WriteLine($"   Оплата готівкою: {amount:0.##} грн");
}
