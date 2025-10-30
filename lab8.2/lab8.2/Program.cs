using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IPaymentProcessor
{
    void ProcessPayment(double amount);
    void RefundPayment(double amount);
}
public class InternalPaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(double amount) { }
    public void RefundPayment(double amount) { }
}
public class ExternalPaymentSystemA
{
    public void MakePayment(double amount) { }
    public void MakeRefund(double amount)
    {
    }
}
public class ExternalPaymentSystemB
    {
        public void SendPayment(double amount) { }
        public void ProcessRefund(double amount) { }
    }
public class PaymentAdapterA : IPaymentProcessor
{
    private ExternalPaymentSystemA _systemA;
    public PaymentAdapterA(ExternalPaymentSystemA systemA)
    {
        _systemA = systemA;
    }
    public void ProcessPayment(double amount)
    {
        _systemA.MakePayment(amount);

    }
    public void RefundPayment(double amount)
    {
        _systemA.MakeRefund(amount); 
    }
}
public class PaymentAdapterB : IPaymentProcessor
{
    private ExternalPaymentSystemB _systemB;
    public PaymentAdapterB(ExternalPaymentSystemB systemB) {
        _systemB = systemB;
    }
    public void ProcessPayment(double amount) {
        _systemB.SendPayment(amount);
    }

    public void RefundPayment(double amount)
    {
        _systemB.ProcessRefund(amount);
    }
}
class Program
{
    static void Main(string[] args)
    {
        IPaymentProcessor interProcessor = new InternalPaymentProcessor();
        interProcessor.ProcessPayment(30);
        interProcessor.RefundPayment(15);

        ExternalPaymentSystemA systemA = new ExternalPaymentSystemA();
        IPaymentProcessor adapterA = new PaymentAdapterA(systemA);
        adapterA.ProcessPayment(40);
        adapterA.RefundPayment(15);
        
        ExternalPaymentSystemB systemB = new ExternalPaymentSystemB();
        IPaymentProcessor adapterB = new PaymentAdapterB(systemB);
        adapterB.ProcessPayment(40);
        adapterB.RefundPayment(20);
    }
}