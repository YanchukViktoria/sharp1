using System;

namespace DeliveryApp;

class CardPayment : IPayment
{
    public string Name => "карткою";

    public void Pay(decimal amount) =>
        Console.WriteLine($"   Оплата карткою: {amount:0.##} грн");
}
