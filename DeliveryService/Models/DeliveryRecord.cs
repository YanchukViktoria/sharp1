namespace DeliveryApp;

class DeliveryRecord
{
    public Order Order { get; }
    public string TransportName { get; }
    public decimal Cost { get; }
    public string PaymentName { get; }

    public DeliveryRecord(Order order, Transport transport, decimal cost, IPayment payment)
    {
        Order = order;
        TransportName = transport.Name;
        Cost = cost;
        PaymentName = payment.Name;
    }

    public override string ToString() =>
        $"{Order} — {TransportName}, {Cost:0.##} грн, оплачено {PaymentName}";
}
