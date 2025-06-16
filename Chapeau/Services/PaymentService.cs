using System;
using System.Collections.Generic;
using System.Linq;
using Chapeau.Models;
using Chapeau.Repositories;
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

        public bool FinishPayment(PaymentInfo payment)
        {
            payment.PaymentDatetime = DateTime.Now;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        int billId = _paymentRepo.InsertBill(payment, conn, transaction);
                        _paymentRepo.InsertPayment(payment, billId, conn, transaction);
                        _paymentRepo.MarkOrderCompleted(payment, conn, transaction);
                        _paymentRepo.FreeTable(payment, conn, transaction);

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
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ FinishPayment error: " + ex.Message);
                return false;
            }
        }
        public bool CreateAndFinishPayment(PaymentInfo payment)
        {
            try
            {
                var summary = _ordersService.GetOrderSummary(payment.TableID);
                if (summary == null || summary.Items == null || !summary.Items.Any())
                    return false;

                payment.OrderID = summary.OrderID;
                payment.VATLow = summary.LowVAT * (payment.TotalAmount / summary.TotalAmount);
                payment.VATHigh = summary.HighVAT * (payment.TotalAmount / summary.TotalAmount);
                payment.PaymentDatetime = DateTime.Now;

                return FinishPayment(payment);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ CreateAndFinishPayment error: " + ex.Message);
                return false;
            }
        }
        public bool CreateAndFinishSplitPayment(List<PaymentInfo> payments)
        {
            var summary = _ordersService.GetOrderSummary(payments.First().TableID);

            if (summary == null || summary.Items == null || !summary.Items.Any())
                return false;

            foreach (var payment in payments)
            {
                payment.OrderID = summary.OrderID;
                payment.PaymentDatetime = DateTime.Now;
                payment.VATLow = summary.LowVAT * (payment.TotalAmount / summary.TotalAmount);
                payment.VATHigh = summary.HighVAT * (payment.TotalAmount / summary.TotalAmount);
            }

            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                var transaction = conn.BeginTransaction();

                try
                {
                    int billId = _paymentRepo.InsertBillMultiplePayments(payments, conn, transaction);

                    foreach (var payment in payments)
                    {
                        _paymentRepo.InsertPayment(payment, billId, conn, transaction);
                    }

                    _paymentRepo.MarkOrderCompleted(payments.First(), conn, transaction);
                    _paymentRepo.FreeTable(payments.First(), conn, transaction);

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}