using Chapeau.Models;
using Chapeau.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Chapeau.Services
{
    public class SplitPaymentService : ISplitPaymentService
    {

        public List<SplitPersonPayment> GenerateSplitPeople(decimal totalAmount, decimal? tip, int numberOfPeople)
        {
            try
            {
                if (numberOfPeople <= 0)
                    throw new ArgumentException("Number of people must be greater than zero.");

                decimal tipAmount = tip ?? 0;
                decimal amountPerPerson = Math.Round((totalAmount + tipAmount) / numberOfPeople, 2);

                return Enumerable.Range(1, numberOfPeople)
                    .Select(i => new SplitPersonPayment
                    {
                        PersonNumber = i,
                        Amount = amountPerPerson,
                        PaymentMethod = PaymentMethod.Cash
                    }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in GenerateSplitPeople: {ex.Message}");
                return new List<SplitPersonPayment>(); // Return empty list to avoid app crash
            }
        }

        public bool ValidateEqualSplit(SplitPaymentViewModel vm, out decimal totalPaid, out decimal requiredAmount, out decimal finalTip, out List<string> validationErrors)
        {
            validationErrors = new();
            decimal tip = vm.TipAmount ?? 0;
            requiredAmount = vm.TotalAmount + tip;
            totalPaid = vm.PersonPayments.Sum(p => p.Amount);
            decimal autoTip = totalPaid - requiredAmount;
            finalTip = tip + (autoTip > 0 ? autoTip : 0);

            for (int i = 0; i < vm.PersonPayments.Count; i++)
            {
                var person = vm.PersonPayments[i];
                decimal expectedMin = Math.Round(requiredAmount / vm.NumberOfPeople, 2);
                if (person.Amount < expectedMin)
                {
                    decimal shortfall = expectedMin - person.Amount;
                    validationErrors.Add($"Person {i + 1} must pay at least €{expectedMin:F2}. You entered €{person.Amount:F2}. Please add €{shortfall:F2} more.");
                }
            }
            if (totalPaid < requiredAmount)
                validationErrors.Add($"Total paid (€{totalPaid:F2}) is less than the required amount (€{requiredAmount:F2}).");

            return validationErrors.Count == 0;
        }

        public List<PaymentInfo> GenerateEqualSplitPayments(SplitPaymentViewModel vm, decimal finalTip)
        {
            try
            {
                if (vm.NumberOfPeople <= 0)
                    throw new ArgumentException("Number of people must be greater than zero.");
                if (vm.PersonPayments == null)
                    throw new ArgumentNullException(nameof(vm.PersonPayments), "PersonPayments list is null.");

                decimal tip = vm.TipAmount ?? 0;
                decimal requiredPerPerson = (vm.TotalAmount + tip) / vm.NumberOfPeople;
                decimal sharedTipPerPerson = tip / vm.NumberOfPeople;

                List<PaymentInfo> payments = new();
                foreach (var person in vm.PersonPayments)
                {
                    decimal overpay = person.Amount > requiredPerPerson ? person.Amount - requiredPerPerson : 0;
                    decimal finalTipForPerson = sharedTipPerPerson + overpay;

                    payments.Add(new PaymentInfo
                    {
                        TableID = vm.TableID,
                        TotalAmountToPay = person.Amount,
                        TipAmount = finalTipForPerson,
                        PaymentMethod = person.PaymentMethod,
                        Feedback = person.Feedback,
                        OrderID = vm.OrderID,
                        PaymentDatetime = DateTime.Now
                    });
                }
                return payments;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in GenerateEqualSplitPayments: {ex.Message}");
                return new List<PaymentInfo>(); // Safe fallback
            }
        }

        public SplitPaymentViewModel InitializeUnequalSplit(int tableId, decimal totalAmount, decimal vatLow, decimal vatHigh)
        {
            return new SplitPaymentViewModel
            {
                TableID = tableId,
                TotalAmount = totalAmount,
                VATLow = vatLow,
                VATHigh = vatHigh,
                TipAmount = 0,
                NumberOfPeople = 0
            };
        }


        public SplitPaymentViewModel SetupUnequalPayment(int tableId, decimal totalAmount, int numberOfPeople, decimal? tipAmount, decimal vatLow, decimal vatHigh, int orderId)
        {
            return new SplitPaymentViewModel
            {
                TableID = tableId,
                TotalAmount = totalAmount,
                VATLow = vatLow,
                VATHigh = vatHigh,
                TipAmount = tipAmount ?? 0,
                NumberOfPeople = numberOfPeople,
                OrderID = orderId
            };
        }

        public bool ValidateUnequalSplit(SplitPaymentViewModel vm, out string? errorMessage)
        {
            decimal totalEntered = vm.PersonPayments.Sum(p => p.Amount);
            if (totalEntered != vm.TotalWithTip)
            {
                errorMessage = $"Total paid (€{totalEntered:F2}) must exactly match the total with tip (€{vm.TotalWithTip:F2}).";
                return false;
            }
            errorMessage = null;
            return true;
        }

        public List<PaymentInfo> GenerateUnequalSplitPayments(SplitPaymentViewModel vm)
        {
            try
            {
                if (vm.PersonPayments == null)
                    throw new ArgumentNullException(nameof(vm.PersonPayments), "PersonPayments list is null.");

                return vm.PersonPayments.Select(person => new PaymentInfo
                {
                    TableID = vm.TableID,
                    TotalAmountToPay = person.Amount,
                    TipAmount = 0,
                    PaymentDatetime = DateTime.Now,
                    Feedback = person.Feedback,
                    PaymentMethod = person.PaymentMethod,
                    OrderID = vm.OrderID
                }).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in GenerateUnequalSplitPayments: {ex.Message}");
                return new List<PaymentInfo>(); // Fallback: return empty list to avoid crash
            }
        }

        public bool ValidateNextPersonPayment(SplitPersonPayment person, decimal remaining, out string? errorMessage)
        {
            if (person.Amount <= 0)
            {
                errorMessage = "Amount must be greater than €0.";
                return false;
            }
            if (person.Amount > remaining)
            {
                errorMessage = $"This person is trying to overpay. Remaining: €{remaining:F2}";
                return false;
            }
            errorMessage = null;
            return true;
        }

        public PaymentInfo CreateNextPayment(SplitPersonPayment person, SplitPaymentViewModel setup, int personIndex)
        {
            try
            {
                if (setup.NumberOfPeople <= 0)
                    throw new ArgumentException("Number of people must be greater than zero.");
                if (setup.TotalAmount <= 0)
                    throw new ArgumentException("Total amount must be greater than zero.");

                return new PaymentInfo
                {
                    TableID = setup.TableID,
                    TotalAmountToPay = person.Amount,
                    TipAmount = setup.TipAmount / setup.NumberOfPeople,
                    PaymentMethod = person.PaymentMethod,
                    Feedback = person.Feedback,
                    VATLow = setup.VATLow * (person.Amount / setup.TotalAmount),
                    VATHigh = setup.VATHigh * (person.Amount / setup.TotalAmount),
                    OrderID = setup.OrderID,
                    PaymentDatetime = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in CreateNextPayment (Person {personIndex}): {ex.Message}");
                return new PaymentInfo(); // Return default empty object to prevent crash
            }
        }

        public decimal GetAlreadyPaid(List<PaymentInfo> payments)
        {
            return payments.Sum(p => p.TotalAmountToPay);
        }

        public SplitPersonPayment? GetFirstPersonPayment(SplitPaymentViewModel vm)
        {
            return vm.PersonPayments.FirstOrDefault();
        }

        public bool IsLastPersonAndIncorrectAmount(int current, int total, decimal amount, decimal remaining, out string? errorMessage)
        {
            if (current == total && amount != remaining)
            {
                errorMessage = $"Last person must pay exactly the remaining amount (€{remaining:F2}). You entered €{amount:F2}.";
                return true;
            }
            errorMessage = null;
            return false;
        }

        public bool IsNotLastAndOverpaying(int current, int total, decimal amount, decimal remaining, out string? errorMessage)
        {
            if (current < total && amount > remaining)
            {
                errorMessage = $"This person is trying to overpay. Remaining: €{remaining:F2}.";
                return true;
            }
            errorMessage = null;
            return false;
        }
    }
}