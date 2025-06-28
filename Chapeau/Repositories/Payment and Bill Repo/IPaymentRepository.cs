using Chapeau.Models;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories.Payment_and_Bill_Repo
{
    public interface IPaymentRepository
    {
        bool FinishPayment(PaymentInfo payment);
        bool FinishSplitPayments(List<PaymentInfo> payments);
        int InsertBill(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction);
        int InsertBillMultiplePayments(List<PaymentInfo> payments, SqlConnection conn, SqlTransaction transaction);
        void InsertPayment(PaymentInfo payment, int billId, SqlConnection conn, SqlTransaction transaction);
        void MarkOrderCompleted(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction);
        void FreeTable(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction);
    }
}
