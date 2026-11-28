using System;
using System.Text;

namespace DeliveryApp;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var service = new DeliveryService();

        Title("1. Створення транспорту і замовлень");

        var bike = new Bike("Велосипед-1");
        var car = new Car("Автомобіль-1");
        var truck = new Truck("Вантажівка-1");
        service.AddTransport(bike);
        service.AddTransport(car);
        service.AddTransport(truck);

        Order documents = service.CreateOrder("Документи", 1, 4);
        Order pizza = service.CreateOrder("Піца", 2, 15);
        Order tv = service.CreateOrder("Телевізор", 25, 8);
        Order furniture = service.CreateOrder("Меблі", 800, 30);
        Order excavator = service.CreateOrder("Екскаватор", 20000, 50);
        Order flowers = service.CreateOrder("Квіти", 1.5m, 3);

        try
        {
            service.CreateOrder("Повітря", 0, 5);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Помилка створення замовлення: {ex.Message}");
        }

        service.PrintTransports();
        service.PrintActiveOrders();
        service.PrintHistory();

        Title("2. Вартість доставки кожним транспортом");

        service.ShowCosts(documents);
        service.ShowCosts(pizza);
        service.ShowCosts(tv);
        service.ShowCosts(furniture);
        service.ShowCosts(excavator);

        Title("3. Призначення замовлень на транспорт");

        service.AssignOrder(pizza, bike);
        service.AssignOrder(tv, bike);
        service.AssignOrder(furniture, car);
        service.AssignOrder(excavator, truck);

        service.AssignOrder(documents, bike);
        service.AssignOrder(flowers, bike);
        service.AssignOrder(documents, car);
        service.AssignOrder(pizza, car);
        service.AssignOrder(furniture, truck);
        service.AssignOrder(tv, truck);

        service.PrintTransports();
        service.PrintActiveOrders();

        Title("4. Доставка з оплатою карткою або готівкою");

        IPayment card = new CardPayment();
        IPayment cash = new CashPayment();

        service.Deliver(tv, cash);
        service.Deliver(documents, card);
        service.Deliver(pizza, cash);
        service.Deliver(documents, cash);

        service.AssignOrder(flowers, bike);
        service.AssignOrder(tv, car);
        service.AssignOrder(documents, car);
        service.Deliver(flowers, card);

        Title("5. Активні замовлення та історія доставок");

        service.PrintTransports();
        service.PrintActiveOrders();
        service.PrintHistory();

        Title("Поліморфізм: одна команда — різні формули");

        Transport[] transports = { bike, car, truck };
        foreach (Transport transport in transports)
        {
            string verdict = transport.CanTake(documents)
                ? $"{transport.CalculateCost(documents):0.##} грн"
                : "не може взяти";
            Console.WriteLine($"{transport.Name}: {verdict}");
        }
    }

    static void Title(string text)
    {
        Console.WriteLine();
        Console.WriteLine($"===== {text} =====");
    }
}
