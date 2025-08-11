using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY17
{
    internal class Program
    {
        class Coupon
        {
            public string Code { get; set; }
            public string Type { get; set; }
            public double Amount { get; set; }

            public Coupon(string code)
            {
                Code = code.ToUpper();

                if (Code.EndsWith("OFF") && double.TryParse(Code.Replace("OFF", ""), out double fixedAmt))
                {
                    Type = "FIXED";
                    Amount = fixedAmt;
                }
                else if (Code.EndsWith("%") && double.TryParse(Code.Replace("%", ""), out double percent))
                {
                    Type = "PERCENT";
                    Amount = percent;
                }
                else if (Code == "FREESHIP")
                {
                    Type = "FREESHIP";
                    Amount = 0;
                }
                else
                {
                    throw new ArgumentException($"Invalid coupon code: {code}");
                }
            }
        }

        static bool IsValidCombo(List<Coupon> combo)
        {
            int percentCount = combo.Count(c => c.Type == "PERCENT");
            if (percentCount > 1) return false;
            return true;
        }

        static double ApplyCoupons(double cartTotal, List<Coupon> coupons)
        {
            double total = cartTotal;
            bool freeShipApplied = false;
            const double SHIPPING_COST = 5.0;

            foreach (var c in coupons)
            {
                if (c.Type == "FIXED")
                {
                    total -= c.Amount;
                }
                else if (c.Type == "PERCENT")
                {
                    total -= (total * c.Amount / 100);
                }
                else if (c.Type == "FREESHIP")
                {
                    freeShipApplied = true;
                }
            }

            if (!freeShipApplied) total += SHIPPING_COST;
            return Math.Max(total, 0);
        }

        static List<List<Coupon>> GenerateSubsets(List<Coupon> coupons)
        {
            var subsets = new List<List<Coupon>>();
            int subsetCount = 1 << coupons.Count;

            for (int i = 0; i < subsetCount; i++)
            {
                var subset = new List<Coupon>();
                for (int j = 0; j < coupons.Count; j++)
                {
                    if ((i & (1 << j)) != 0)
                        subset.Add(coupons[j]);
                }
                subsets.Add(subset);
            }

            return subsets;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(" E-Commerce Coupon Stack Tester \n");

            Console.Write("Enter cart total: ");
            double cartTotal = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter coupon codes (comma separated, e.g., 10OFF,FREESHIP,15%): ");
            var couponCodes = Console.ReadLine().Split(',')
                                               .Select(c => c.Trim())
                                               .Where(c => !string.IsNullOrEmpty(c))
                                               .ToList();

            List<Coupon> coupons = new List<Coupon>();
            try
            {
                foreach (var code in couponCodes)
                    coupons.Add(new Coupon(code));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }

            double bestPayable = cartTotal;
            List<Coupon> bestStack = new List<Coupon>();

            var allStacks = GenerateSubsets(coupons);
            foreach (var stack in allStacks)
            {
                if (IsValidCombo(stack))
                {
                    double payable = ApplyCoupons(cartTotal, stack);
                    if (payable < bestPayable)
                    {
                        bestPayable = payable;
                        bestStack = stack;
                    }
                }
            }

            Console.WriteLine("\nBest Stack Result ");
            if (bestStack.Count == 0)
            {
                Console.WriteLine("No coupons applied.");
            }
            else
            {
                Console.WriteLine("Coupons: " + string.Join(", ", bestStack.Select(c => c.Code)));
            }
            Console.WriteLine($"Final Payable: {bestPayable:C2}");
            Console.WriteLine($"You saved: {(cartTotal - bestPayable):C2}");
        }
    }
}

