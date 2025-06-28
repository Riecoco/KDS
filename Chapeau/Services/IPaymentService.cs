using Chapeau.Models.OrdersModels;
using Chapeau.Models;


namespace Chapeau.Services
{
    public interface IPaymentService
    {
        bool FinishPayment(PaymentInfo payment, out string? errorMessage);
        bool CreateAndFinishPayment(PaymentInfo payment);
        bool CreateAndFinishSplitPayment(List<PaymentInfo> payments);
        (decimal lowVAT, decimal highVAT) CalculateVAT(List<OrderItem> items);
        (decimal vatLow, decimal vatHigh) GetVATFromTableID(int tableId);
        void PrepareSinglePaymentInfo(PaymentInfo payment, Order order);

    }
}