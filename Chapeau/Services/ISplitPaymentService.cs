using Chapeau.Models;
using Chapeau.ViewModels;

namespace Chapeau.Services
{
    public interface ISplitPaymentService
    {
        //helper Methods for the controller
        
        List<SplitPersonPayment> GenerateSplitPeople(decimal totalAmount, decimal? tip, int numberOfPeople);
        bool ValidateEqualSplit(SplitPaymentViewModel vm, out decimal totalPaid, out decimal requiredAmount, out decimal finalTip, out List<string> validationErrors);
        List<PaymentInfo> GenerateEqualSplitPayments(SplitPaymentViewModel vm, decimal finalTip);
        SplitPaymentViewModel SetupSplit(int tableId, decimal totalAmount, decimal vatLow, decimal vatHigh,
        int numberOfPeople = 0, decimal? tipAmount = 0, int? orderId = null);
        bool ValidateUnequalSplit(SplitPaymentViewModel vm, out string? errorMessage);
        List<PaymentInfo> GenerateUnequalSplitPayments(SplitPaymentViewModel vm);
        bool ValidateNextPersonPayment(SplitPersonPayment person, decimal remaining, out string? errorMessage);
        PaymentInfo CreateNextPayment(SplitPersonPayment person, SplitPaymentViewModel setup, int personIndex);
        decimal GetAlreadyPaid(List<PaymentInfo> payments);
        SplitPersonPayment? GetFirstPersonPayment(SplitPaymentViewModel vm);
        bool IsLastPersonAndIncorrectAmount(int current, int total, decimal amount, decimal remaining, out string? errorMessage);
        bool IsNotLastAndOverpaying(int current, int total, decimal amount, decimal remaining, out string? errorMessage);
    }
}
