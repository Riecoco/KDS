using Chapeau.Models;
using Chapeau.ViewModels;

namespace Chapeau.Services
{
    public interface IPaymentService
    {
        bool FinishPayment(PaymentInfo payment);
        bool CreateAndFinishPayment(PaymentInfo payment);
        bool CreateAndFinishSplitPayment(List<PaymentInfo> payments);
        (decimal lowVAT, decimal highVAT) CalculateVAT(List<OrderItemSummary> items);
        (decimal vatLow, decimal vatHigh) GetVATFromTableID(int tableId);
        void PrepareSinglePaymentInfo(PaymentInfo payment, OrderSummary order);
    }
}