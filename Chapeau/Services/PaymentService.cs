using Chapeau.Models;
using Chapeau.Repositories.Payment_and_Bill_Repo;
using Chapeau.Services.OrdersServices;
using Chapeau.ViewModels;
using Chapeau.Models.OrdersModels;

namespace Chapeau.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly IOrderService _orderService;

        public PaymentService(IPaymentRepository paymentRepo, IConfiguration configuration, IOrderService orderService)
        {
            _orderService = orderService;
            _paymentRepo = paymentRepo;
        }

        // Extracts the VAT portion from a price that already includes VAT.
        public (decimal lowVAT, decimal highVAT) CalculateVAT(List<OrderItem> items)
        {
            decimal low = 0;
            decimal high = 0;

            foreach (var item in items)
            {
                var vatRate = item.MenuItem?.VatRate ?? 0m;
                var price = item.MenuItem?.Price ?? 0m;
                var total = price * item.Quantity;

                if (vatRate == 0.09m)
                {
                    low += total * (0.09m / 1.09m);
                }
                else if (vatRate == 0.21m)
                {
                    high += total * (0.21m / 1.21m);
                }
            }

            return (low, high);
        }

        // Prepares the payment info by calculating total amount, VAT, and setting the order ID.
        public void PrepareSinglePaymentInfo(PaymentInfo payment, Order order)
        {
            decimal tip = payment.TipAmount ?? 0;
            payment.TotalAmountToPay = order.TotalAmount + tip;

            var (lowVAT, highVAT) = CalculateVAT(order.Items);
            payment.VATLow = lowVAT;
            payment.VATHigh = highVAT;

            payment.PaymentDatetime = DateTime.Now;
            payment.OrderID = order.OrderID;
        }

        // Finalizes a payment by inserting the bill and payment details, marking the order as completed, and freeing the table.
        public bool FinishPayment(PaymentInfo payment)
        {
            payment.PaymentDatetime = DateTime.Now;

            try
            {
                _paymentRepo.FinishPayment(payment);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ FinishPayment error: " + ex.Message);
                return false;
            }
        }

        // Finalizes a payment by inserting the bill and payment details, marking the order as completed, and freeing the table.
        public bool FinishPayment(PaymentInfo payment, out string? errorMessage)
        {
            try
            {
                bool result = _paymentRepo.FinishPayment(payment);
                errorMessage = result ? null : "Repository failed to save payment.";
                return result;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // Fills in missing payment details (like OrderID and datetime) and finalizes a single payment.
        public bool CreateAndFinishPayment(PaymentInfo payment)
        {
            try
            {
                var summary = _orderService.GetOrderWithDetails(payment.TableID);
                if (!_orderService.IsValidOrder(summary)) return false;

                payment.OrderID = summary.OrderID;
                payment.PaymentDatetime = DateTime.Now;

                return _paymentRepo.FinishPayment(payment);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ CreateAndFinishPayment error: " + ex.Message);
                return false;
            }
        }

        // Creates and finalizes a split payment for multiple people at the same table.
        public bool CreateAndFinishSplitPayment(List<PaymentInfo> payments)
        {
            if (payments == null || payments.Count == 0)
                return false;

            var summary = _orderService.GetOrderWithDetails(payments[0].TableID);
            if (!_orderService.IsValidOrder(summary)) return false;

            PrepareSplitPayments(payments, summary);

            try
            {
                return _paymentRepo.FinishSplitPayments(payments);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ SplitPayment error: " + ex.Message);
                return false;
            }
        }

        // Fills in VATLow and VATHigh for each person.
        private void PrepareSplitPayments(List<PaymentInfo> payments, Order summary)
        {
            foreach (var payment in payments)
            {
                payment.OrderID = summary.OrderID;
                payment.PaymentDatetime = DateTime.Now;

                decimal baseAmount = payment.TotalAmountToPay - (payment.TipAmount ?? 0);

                var (lowVAT, highVAT) = CalculateVAT(summary.Items);

                decimal totalVAT = lowVAT + highVAT;
                if (totalVAT == 0)
                {
                    payment.VATLow = 0;
                    payment.VATHigh = 0;
                }
                else
                {
                    decimal lowRatio = lowVAT / totalVAT;
                    decimal highRatio = highVAT / totalVAT;

                    payment.VATLow = (baseAmount * lowRatio) * (0.09m / 1.09m);
                    payment.VATHigh = (baseAmount * highRatio) * (0.21m / 1.21m);
                }
            }
        }

        // Retrieves VAT from the order summary of a specific table.
        public (decimal vatLow, decimal vatHigh) GetVATFromTableID(int tableId)
        {
            var order = _orderService.GetOrderWithDetails(tableId);
            if (order == null || order.Items == null)
                throw new Exception("Order not found or has no items.");

            return CalculateVAT(order.Items);
        }
    }
}