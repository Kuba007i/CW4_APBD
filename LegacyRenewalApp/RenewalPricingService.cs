using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class RenewalPricingService : IRenewalPricingService
    {
        private const decimal DefaultTaxRate = 0.20m;
        private const decimal MinimumDiscountedSubtotal = 300m;
        private const decimal MinimumInvoiceAmount = 500m;
        private const int MaxLoyaltyPointsToUse = 200;

        public RenewalPricingResult Calculate(
            Customer customer,
            SubscriptionPlan plan,
            string normalizedPlanCode,
            int seatCount,
            string normalizedPaymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
            decimal discountAmount = 0m;
            var notes = new List<string>();

            discountAmount += CalculateSegmentDiscount(customer, plan, baseAmount, notes);
            discountAmount += CalculateLoyaltyDiscount(customer, baseAmount, notes);
            discountAmount += CalculateSeatDiscount(seatCount, baseAmount, notes);
            discountAmount += CalculatePointsDiscount(customer, useLoyaltyPoints, notes);

            decimal subtotalAfterDiscount = baseAmount - discountAmount;
            if (subtotalAfterDiscount < MinimumDiscountedSubtotal)
            {
                subtotalAfterDiscount = MinimumDiscountedSubtotal;
                notes.Add("minimum discounted subtotal applied");
            }

            decimal supportFee = CalculateSupportFee(includePremiumSupport, normalizedPlanCode, notes);
            decimal paymentFee = CalculatePaymentFee(normalizedPaymentMethod, subtotalAfterDiscount, supportFee, notes);

            decimal taxRate = GetTaxRate(customer.Country);
            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxBase * taxRate;
            decimal finalAmount = taxBase + taxAmount;

            if (finalAmount < MinimumInvoiceAmount)
            {
                finalAmount = MinimumInvoiceAmount;
                notes.Add("minimum invoice amount applied");
            }

            return new RenewalPricingResult
            {
                BaseAmount = RoundMoney(baseAmount),
                DiscountAmount = RoundMoney(discountAmount),
                SupportFee = RoundMoney(supportFee),
                PaymentFee = RoundMoney(paymentFee),
                TaxAmount = RoundMoney(taxAmount),
                FinalAmount = RoundMoney(finalAmount),
                Notes = string.Join("; ", notes).Trim()
            };
        }

        private static decimal CalculateSegmentDiscount(
            Customer customer,
            SubscriptionPlan plan,
            decimal baseAmount,
            List<string> notes)
        {
            if (customer.Segment == "Silver")
            {
                notes.Add("silver discount");
                return baseAmount * 0.05m;
            }

            if (customer.Segment == "Gold")
            {
                notes.Add("gold discount");
                return baseAmount * 0.10m;
            }

            if (customer.Segment == "Platinum")
            {
                notes.Add("platinum discount");
                return baseAmount * 0.15m;
            }

            if (customer.Segment == "Education" && plan.IsEducationEligible)
            {
                notes.Add("education discount");
                return baseAmount * 0.20m;
            }

            return 0m;
        }

        private static decimal CalculateLoyaltyDiscount(Customer customer, decimal baseAmount, List<string> notes)
        {
            if (customer.YearsWithCompany >= 5)
            {
                notes.Add("long-term loyalty discount");
                return baseAmount * 0.07m;
            }

            if (customer.YearsWithCompany >= 2)
            {
                notes.Add("basic loyalty discount");
                return baseAmount * 0.03m;
            }

            return 0m;
        }

        private static decimal CalculateSeatDiscount(int seatCount, decimal baseAmount, List<string> notes)
        {
            if (seatCount >= 50)
            {
                notes.Add("large team discount");
                return baseAmount * 0.12m;
            }

            if (seatCount >= 20)
            {
                notes.Add("medium team discount");
                return baseAmount * 0.08m;
            }

            if (seatCount >= 10)
            {
                notes.Add("small team discount");
                return baseAmount * 0.04m;
            }

            return 0m;
        }

        private static decimal CalculatePointsDiscount(Customer customer, bool useLoyaltyPoints, List<string> notes)
        {
            if (!useLoyaltyPoints || customer.LoyaltyPoints <= 0)
            {
                return 0m;
            }

            int pointsToUse = Math.Min(customer.LoyaltyPoints, MaxLoyaltyPointsToUse);
            notes.Add($"loyalty points used: {pointsToUse}");
            return pointsToUse;
        }

        private static decimal CalculateSupportFee(bool includePremiumSupport, string normalizedPlanCode, List<string> notes)
        {
            if (!includePremiumSupport)
            {
                return 0m;
            }

            decimal supportFee = 0m;

            if (normalizedPlanCode == "START")
            {
                supportFee = 250m;
            }
            else if (normalizedPlanCode == "PRO")
            {
                supportFee = 400m;
            }
            else if (normalizedPlanCode == "ENTERPRISE")
            {
                supportFee = 700m;
            }

            notes.Add("premium support included");
            return supportFee;
        }

        private static decimal CalculatePaymentFee(
            string normalizedPaymentMethod,
            decimal subtotalAfterDiscount,
            decimal supportFee,
            List<string> notes)
        {
            decimal feeBase = subtotalAfterDiscount + supportFee;

            if (normalizedPaymentMethod == "CARD")
            {
                notes.Add("card payment fee");
                return feeBase * 0.02m;
            }

            if (normalizedPaymentMethod == "BANK_TRANSFER")
            {
                notes.Add("bank transfer fee");
                return feeBase * 0.01m;
            }

            if (normalizedPaymentMethod == "PAYPAL")
            {
                notes.Add("paypal fee");
                return feeBase * 0.035m;
            }

            if (normalizedPaymentMethod == "INVOICE")
            {
                notes.Add("invoice payment");
                return 0m;
            }

            throw new ArgumentException("Unsupported payment method");
        }

        private static decimal GetTaxRate(string country)
        {
            if (country == "Poland")
            {
                return 0.23m;
            }

            if (country == "Germany")
            {
                return 0.19m;
            }

            if (country == "Czech Republic")
            {
                return 0.21m;
            }

            if (country == "Norway")
            {
                return 0.25m;
            }

            return DefaultTaxRate;
        }

        private static decimal RoundMoney(decimal value)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }
    }
}