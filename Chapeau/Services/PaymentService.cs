using Chapeau.Models;
using Chapeau.Repositories.Payment_and_Bill_Repo;
using Chapeau.Services.OrdersServices;
using Chapeau.ViewModels;
using Microsoft.Data.SqlClient;


namespace Chapeau.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly string _connectionString;
        private readonly IOrdersService _ordersService;

        public PaymentService(IPaymentRepository paymentRepo, IConfiguration configuration, IOrdersService ordersService)
        {
            _ordersService = ordersService;
            _paymentRepo = paymentRepo;
            _connectionString = configuration.GetConnectionString("g3project");
        }

        //extractig the VAT portion from a price that already includes VAT : since in the restuarats prices are inclusive of VAT
        public (decimal lowVAT, decimal highVAT) CalculateVAT(List<OrderItemSummary> items)
        {
            decimal low = 0;
            decimal high = 0;

            foreach (var item in items)
            {
                if (item.VATRate == 0.09m)
                {
                    low += item.TotalPrice * (0.09m / 1.09m);
                }
                else if (item.VATRate == 0.21m)
                {
                    high += item.TotalPrice * (0.21m / 1.21m);
                }
            }

            return (low, high);
        }

        // Prepares the payment info by calculating total amount, VAT, and setting the order ID.
        public void PrepareSinglePaymentInfo(PaymentInfo payment, OrderSummary order)
        {
            decimal tip = payment.TipAmount ?? 0;
            payment.TotalAmountToPay = order.TotalAmount + tip;

            var (lowVAT, highVAT) = CalculateVAT(order.Items);
            payment.VATLow = lowVAT;
            payment.VATHigh = highVAT;

            payment.PaymentDatetime = DateTime.Now;
            payment.OrderID = order.OrderID;
        }

        // Finalizes a payment by inserting the bill and payment details into the database, marking the order as completed, and freeing the table.
        public bool FinishPayment(PaymentInfo payment)
        {
            payment.PaymentDatetime = DateTime.Now;

            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var transaction = conn.BeginTransaction();

                try
                {
                    ExecuteSinglePayment(payment, conn, transaction);
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    Console.WriteLine("❌ FinishPayment transaction error: " + ex.Message);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ FinishPayment error: " + ex.Message);
                return false;
            }
        }

        public void PrepareSinglePaymentInfo(PaymentInfo payment, OrderSummary order)
        {
            decimal tip = payment.TipAmount ?? 0;
            payment.TotalAmountToPay = order.TotalAmount + tip;

            var (lowVAT, highVAT) = CalculateVAT(order.Items);
            payment.VATLow = lowVAT;
            payment.VATHigh = highVAT;

            payment.PaymentDatetime = DateTime.Now;
            payment.OrderID = order.OrderID;
        }


        // Executes a single payment by inserting the bill, payment, marking the order as completed, and freeing the table.
        private void ExecuteSinglePayment(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction)
        {
            int billId = _paymentRepo.InsertBill(payment, conn, transaction);
            _paymentRepo.InsertPayment(payment, billId, conn, transaction);
            _paymentRepo.MarkOrderCompleted(payment, conn, transaction);
            _paymentRepo.FreeTable(payment, conn, transaction);
        }


        //// Fills in missing payment details (like OrderID and datetime) and finalizes a single payment.
        public bool CreateAndFinishPayment(PaymentInfo payment)
        {
            try
            {
                var summary = _ordersService.GetOrderSummary(payment.TableID);
                if (!IsValidOrder(summary)) return false;

                payment.OrderID = summary.OrderID;
                payment.PaymentDatetime = DateTime.Now;

                return FinishPayment(payment);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ CreateAndFinishPayment error: " + ex.Message);
                return false;
            }
        }

        // Creates and finalizes a split payment for multiple people at the same table.
        // It prepares the payment details for each person, calculates VAT, and executes the payments in
        public bool CreateAndFinishSplitPayment(List<PaymentInfo> payments)
        {
            var summary = _ordersService.GetOrderSummary(payments.First().TableID);
            if (!IsValidOrder(summary)) return false;

            PrepareSplitPayments(payments, summary);

            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var transaction = conn.BeginTransaction();

                try
                {
                    ExecuteMultiplePayments(payments, conn, transaction);
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    Console.WriteLine("❌ SplitPayment transaction error: " + ex.Message);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ SplitPayment connection error: " + ex.Message);
                return false;
            }
        }

        //Fills in VATLow and VATHigh for each person.
        private void PrepareSplitPayments(List<PaymentInfo> payments, OrderSummary summary)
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
            var order = _ordersService.GetOrderSummary(tableId);
            if (order == null || order.Items == null)
                throw new Exception("Order not found or has no items.");

            return CalculateVAT(order.Items);
        }


        // Executes multiple payments in a transaction, inserting bills and marking orders as completed.
        private void ExecuteMultiplePayments(List<PaymentInfo> payments, SqlConnection conn, SqlTransaction transaction)
        {
            int billId = _paymentRepo.InsertBillMultiplePayments(payments, conn, transaction);

            foreach (var payment in payments)
            {
                _paymentRepo.InsertPayment(payment, billId, conn, transaction);
            }

            _paymentRepo.MarkOrderCompleted(payments.First(), conn, transaction);
            _paymentRepo.FreeTable(payments.First(), conn, transaction);
        }


        // Checks if the order summary is valid (not null and has items).
        private bool IsValidOrder(OrderSummary? summary)
        {
            return summary != null && summary.Items != null && summary.Items.Any();
        }
    }
}