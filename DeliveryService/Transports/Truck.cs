namespace DeliveryApp;

class Truck : Transport
{
    public Truck(string name) : base(name, 10000) { }

    public override decimal CalculateCost(Order order) =>
        200 + 15 * order.Distance + 0.5m * order.Weight;
}
