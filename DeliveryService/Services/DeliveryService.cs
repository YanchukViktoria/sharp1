using System;
using System.Collections.Generic;

namespace DeliveryApp;

class DeliveryService
{
    private readonly List<Transport> _transports = new List<Transport>();
    private readonly List<Order> _orders = new List<Order>();
    private readonly Dictionary<Order, Transport> _activeOrders = new Dictionary<Order, Transport>();
    private readonly List<DeliveryRecord> _history = new List<DeliveryRecord>();
    private int _nextOrderNumber = 1;

    public void AddTransport(Transport transport)
    {
        _transports.Add(transport);
        Console.WriteLine($"Додано транспорт: {transport}");
    }

    public Order CreateOrder(string description, decimal weight, decimal distance)
    {
        var order = new Order(_nextOrderNumber, description, weight, distance);
        _nextOrderNumber++;
        _orders.Add(order);
        Console.WriteLine($"Створено замовлення {order}");
        return order;
    }

    public void ShowCosts(Order order)
    {
        Console.WriteLine($"Вартість доставки замовлення {order}:");
        bool anyFits = false;

        foreach (Transport transport in _transports)
        {
            if (transport.CanTake(order))
            {
                Console.WriteLine($"   {transport.Name}: {transport.CalculateCost(order):0.##} грн ({transport.Status})");
                anyFits = true;
            }
        }

        if (!anyFits)
            Console.WriteLine("   Жоден транспорт не може взяти це замовлення");
    }

    public bool AssignOrder(Order order, Transport transport)
    {
        Console.Write($"Призначення {order} на {transport.Name}: ");

        if (_activeOrders.ContainsKey(order))
        {
            Console.WriteLine($"відмова — замовлення вже везе {_activeOrders[order].Name}");
            return false;
        }
        if (!_orders.Contains(order))
        {
            Console.WriteLine("відмова — замовлення вже доставлене або не належить службі");
            return false;
        }
        if (transport.IsBusy)
        {
            Console.WriteLine("відмова — транспорт зайнятий");
            return false;
        }
        if (!transport.CanTake(order))
        {
            Console.WriteLine("відмова — транспорт не може взяти це замовлення");
            return false;
        }

        transport.Occupy();
        _orders.Remove(order);
        _activeOrders.Add(order, transport);
        Console.WriteLine($"успішно, {transport.Name} тепер {transport.Status}");
        return true;
    }

    public bool Deliver(Order order, IPayment payment)
    {
        Console.WriteLine($"Доставка {order}:");

        if (!_activeOrders.ContainsKey(order))
        {
            Console.WriteLine("   Помилка — замовлення не призначене на транспорт");
            return false;
        }

        Transport transport = _activeOrders[order];
        decimal cost = transport.CalculateCost(order);

        payment.Pay(cost);
        transport.Release();
        _activeOrders.Remove(order);
        _history.Add(new DeliveryRecord(order, transport, cost, payment));

        Console.WriteLine($"   Доставлено. {transport.Name} тепер {transport.Status}");
        return true;
    }

    public void PrintTransports()
    {
        Console.WriteLine("Транспорт:");
        foreach (Transport transport in _transports)
            Console.WriteLine($"   {transport} — {transport.Status}");
    }

    public void PrintActiveOrders()
    {
        Console.WriteLine("Активні замовлення:");
        if (_activeOrders.Count == 0)
            Console.WriteLine("   (немає)");

        foreach (var pair in _activeOrders)
            Console.WriteLine($"   {pair.Key} — везе {pair.Value.Name}");
    }

    public void PrintHistory()
    {
        Console.WriteLine("Історія доставок:");
        if (_history.Count == 0)
            Console.WriteLine("   (порожня)");

        foreach (DeliveryRecord record in _history)
            Console.WriteLine($"   {record}");
    }
}
