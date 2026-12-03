using System;

interface IPayment
{
    void Pay(decimal amount);
}

class CardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата карткою: {amount} грн");
    }
}

class CashPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата готiвкою: {amount} грн");
    }
}

class Order
{
    private IPayment payment;
    public Order(IPayment payment)
    {
        this.payment = payment;
    }
    public void SetPayment(IPayment payment)
    {
        this.payment = payment;
    }
    public void Pay(decimal amount)
    {
        payment.Pay(amount);
    }
}

class Program
{
    static void Main()
    {
        Order order = new Order(new CardPayment());
        order.Pay(500);
        order.SetPayment(new CashPayment());
        order.Pay(500);
    }
}
