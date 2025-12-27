namespace QuickMartTraders
{
    public class SaleTransaction
    {
        // •	InvoiceNo (string) — unique identifier (example: INV1001)
        // •	CustomerName (string)
        // •	ItemName (string)
        // •	Quantity (int)
        // •	PurchaseAmount (decimal) — total purchase cost for the invoice (not per-unit)
        // •	SellingAmount (decimal) — total selling amount for the invoice (not per-unit)
        // •	ProfitOrLossStatus (string) — PROFIT / LOSS / BREAK-EVEN (calculated)
        // •	ProfitOrLossAmount (decimal) — calculated
        // •	ProfitMarginPercent (decimal) — calculated (relative to PurchaseAmount)

        public string? InvoiceNo { get; set; }
        public string? CustomerName { get; set; }
        public string? ItemName { get; set; }
        public int? Quantity { get; set; }
        public double? PurchaseAmount { get; set; }
        public double? SellingAmount { get; set; }
        public string? ProfitOrLossStatus { get; set; }
        public double? ProfitOrLossAmount { get; set; }
        public double? ProfitMarginPercent { get; set; }

        public SaleTransaction()
        {

        }

        public void AddTransaction()
        {
            //Invoice Number
            while (string.IsNullOrWhiteSpace(InvoiceNo))
            {
                Console.Write("Enter Invoice No : ");
                InvoiceNo = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(InvoiceNo)) Console.WriteLine("InvoiceNo Can't be EMPTY !!!");
            }

            //Customer Name
            while (string.IsNullOrWhiteSpace(CustomerName))
            {
                Console.Write("Enter Customer Name : ");
                CustomerName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(CustomerName)) Console.WriteLine("Customer Name Can't be EMPTY !!!");
            }

            //Item Name
            while (string.IsNullOrWhiteSpace(ItemName))
            {
                Console.Write("Enter Item Name : ");
                ItemName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(ItemName)) Console.WriteLine("Item Name Can't be EMPTY !!!");
            }

            //Quantity
            int quantity = 0;
            while (quantity <= 0)
            {
                Console.Write("Enter Quantity: ");
                if (!int.TryParse(Console.ReadLine(), out quantity) || quantity <= 0)
                {
                    Console.WriteLine("Error: Quantity must be greater than 0.");
                    quantity = 0;
                }
            }

            //PurchaseAmount (TOTAL)
            double purchaseAmount = 0;
            while (purchaseAmount <= 0)
            {
                Console.Write("Enter PurchaseAmount: ");
                if (!double.TryParse(Console.ReadLine(), out purchaseAmount) || purchaseAmount <= 0)
                {
                    Console.WriteLine("Error: PurchaseAmount must be greater than 0.");
                    purchaseAmount = 0;
                }
            }

            //SellingAmount (TOTAL)
            double sellingAmount = -1;
            while (sellingAmount < 0)
            {
                Console.Write("Enter SellingAmount: ");
                if (!double.TryParse(Console.ReadLine(), out sellingAmount) || sellingAmount < 0)
                {
                    Console.WriteLine("Error: SellingAmount must be greater than or equal to 0.");
                    sellingAmount = -1;
                }
            }

            double profitOrLossAmount = sellingAmount - purchaseAmount;
            string profitOrLossStatus = profitOrLossAmount > 0 ? "PROFIT" : profitOrLossAmount < 0 ? "LOSS" : "BREAK-EVEN";
            double profitMarginPercent = (profitOrLossAmount / purchaseAmount) * 100;

            Quantity = quantity;
            PurchaseAmount = purchaseAmount;
            SellingAmount = sellingAmount;
            ProfitOrLossStatus = profitOrLossStatus;
            ProfitOrLossAmount = profitOrLossAmount;
            ProfitMarginPercent = profitMarginPercent;
        }

        // View Transaction Method
        public void ViewTransaction()
        {
            if (string.IsNullOrWhiteSpace(InvoiceNo))
            {
                Console.WriteLine("No transaction available. Please create a new transaction first.");
                return;
            }

            Console.WriteLine("\n========== INVOICE ==========");
            Console.WriteLine($"Invoice No: {InvoiceNo}");
            Console.WriteLine($"Customer Name: {CustomerName}");
            Console.WriteLine($"Item Name: {ItemName}");
            Console.WriteLine($"Quantity: {Quantity}");
            Console.WriteLine($"Purchase Amount: {PurchaseAmount:F2}");
            Console.WriteLine($"Selling Amount: {SellingAmount:F2}");
            Console.WriteLine($"Profit/Loss Status: {ProfitOrLossStatus}");
            Console.WriteLine($"Profit/Loss Amount: {ProfitOrLossAmount:F2}");
            Console.WriteLine($"Profit Margin Percent: {ProfitMarginPercent:F2}%");
            Console.WriteLine("=============================\n");
        }

        // Calculate Transaction Method
        public void CalculateTransaction()
        {
            if (string.IsNullOrWhiteSpace(InvoiceNo))
            {
                Console.WriteLine("No transaction available. Please create a new transaction first.");
                return;
            }

            double difference = SellingAmount.Value - PurchaseAmount.Value;

            if (difference > 0)
            {
                ProfitOrLossStatus = "PROFIT";
                ProfitOrLossAmount = difference;
            }
            else if (difference < 0)
            {
                ProfitOrLossStatus = "LOSS";
                ProfitOrLossAmount = -difference;
            }
            else
            {
                ProfitOrLossStatus = "BREAK-EVEN";
                ProfitOrLossAmount = 0;
            }

            ProfitMarginPercent = ProfitOrLossAmount.Value / PurchaseAmount.Value * 100;

            ViewTransaction();
        }
    }
}