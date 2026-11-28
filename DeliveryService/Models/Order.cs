using System;

namespace DeliveryApp;

class Order
{
    private decimal _weight;
    private decimal _distance;

    public int Number { get; }
    public string Description { get; }

    public decimal Weight
    {
        get { return _weight; }
        private set
        {
            if (value <= 0)
                throw new ArgumentException("Вага має бути більшою за 0");
            _weight = value;
        }
    }

    public decimal Distance
    {
        get { return _distance; }
        private set
        {
            if (value <= 0)
                throw new ArgumentException("Відстань має бути більшою за 0");
            _distance = value;
        }
    }

    public Order(int number, string description, decimal weight, decimal distance)
    {
        Number = number;
        Description = description;
        Weight = weight;
        Distance = distance;
    }

    public override string ToString() =>
        $"№{Number} \"{Description}\" ({Weight} кг, {Distance} км)";
}
