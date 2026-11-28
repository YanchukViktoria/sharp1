namespace DeliveryApp;

abstract class Transport
{
    private bool _isBusy;

    public string Name { get; }
    public decimal MaxWeight { get; }
    public bool IsBusy => _isBusy;
    public string Status => IsBusy ? "зайнятий" : "вільний";

    protected Transport(string name, decimal maxWeight)
    {
        Name = name;
        MaxWeight = maxWeight;
    }

    public abstract decimal CalculateCost(Order order);

    public virtual bool CanTake(Order order) => order.Weight <= MaxWeight;

    public void Occupy() => _isBusy = true;
    public void Release() => _isBusy = false;

    public override string ToString() => $"{Name} ({GetType().Name}, до {MaxWeight} кг)";
}
