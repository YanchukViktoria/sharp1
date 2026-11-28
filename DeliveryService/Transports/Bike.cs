namespace DeliveryApp;

class Bike : Transport
{
    public const decimal MaxDistance = 10;

    public Bike(string name) : base(name, 5) { }

    public override decimal CalculateCost(Order order) => 20 + 5 * order.Distance;

    public override bool CanTake(Order order) =>
        base.CanTake(order) && order.Distance <= MaxDistance;
}
