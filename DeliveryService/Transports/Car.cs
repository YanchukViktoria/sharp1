namespace DeliveryApp;

class Car : Transport
{
    public Car(string name) : base(name, 300) { }

    public override decimal CalculateCost(Order order) =>
        50 + 8 * order.Distance + 1 * order.Weight;
}
