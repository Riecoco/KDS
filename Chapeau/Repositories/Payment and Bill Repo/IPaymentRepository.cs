using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapeau.Models;
using Chapeau.ViewModels;
using Microsoft.Data.SqlClient;

namespace Chapeau.Repositories.Payment_and_Bill_Repo
{
    public interface IPaymentRepository
    {
        bool FinishPayment(PaymentInfo payment);
        int InsertBill(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction);
        int InsertBillMultiplePayments(List<PaymentInfo> payments, SqlConnection conn, SqlTransaction transaction);

        void InsertPayment(PaymentInfo payment, int billId, SqlConnection conn, SqlTransaction transaction);
        void MarkOrderCompleted(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction);
        void FreeTable(PaymentInfo payment, SqlConnection conn, SqlTransaction transaction);
    }
}