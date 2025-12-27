namespace MediSureClinic
{
    public class PatientBill
    {
        // •	BillId (string) — unique identifier (example: BILL1001)
        // •	PatientName (string)
        // •	HasInsurance (bool) — true if the patient is insured
        // •	ConsultationFee (decimal)
        // •	LabCharges (decimal)
        // •	MedicineCharges (decimal)
        // •	GrossAmount (decimal) — calculated (not typed by user)
        // •	DiscountAmount (decimal) — calculated (not typed by user)
        // •	FinalPayable (decimal) — calculated (not typed by user)

        public string? Id = "";
        public string? PatientName { get; set; }
        public bool? HasInsurance { get; set; }
        public double? ConsultationFee = 0;
        public double? LabCharges = 0;
        public double? MedicineCharges = 0;
        public double? GrossAmount { private get; set; }
        public double? DiscountAmount { private get; set; }
        public double? FinalPayable { private get; set; }

        public PatientBill()
        {

        }

        // Create/Register Method
        // •	BillId
        // •	PatientName
        // •	HasInsurance (Y/N)
        // •	ConsultationFee
        // •	LabCharges
        // •	MedicineCharges

        // Expected behavior:
        // •	Validate BillId is non-empty.
        // •	Validate fees: ConsultationFee must be > 0; LabCharges and MedicineCharges must be >= 0.
        // •	Compute GrossAmount, DiscountAmount, and FinalPayable using the billing rules below.
        // •	Store the computed object as LastBill and set HasLastBill = true.

        public void Register()
        {
            //Bill ID
            while (string.IsNullOrWhiteSpace(Id))
            {
                Console.Write("Bill ID : ");
                Id = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(Id)) Console.WriteLine("Bill ID Can't be EMPTY !!!");
            }

            //Name
            Console.Write("Enter Patient Name : ");
            PatientName = Console.ReadLine();

            //Insurance
            Console.Write("Is the patient insured? (Y/N): ");
            string? temp = Console.ReadLine();
            HasInsurance = temp?.ToLower() == "y";


            // Consultation Fee
            while (ConsultationFee <= 0)
            {
                Console.Write("Enter Consultation Fee: ");
                if (!double.TryParse(Console.ReadLine(), out double consultationInput))
                {
                    Console.WriteLine("Please enter a valid number");
                    continue;
                }
                ConsultationFee = consultationInput;
                if (ConsultationFee <= 0) Console.WriteLine("Consultation Fees must be MORE than 0");
            }

            // Lab Charges
            while (LabCharges <= 0)
            {
                Console.Write("Enter Lab Chargers : ");
                if (!double.TryParse(Console.ReadLine(), out double labInput))
                {
                    Console.WriteLine("Please enter a valid number");
                    continue;
                }
                LabCharges = labInput;
                if (LabCharges <= 0) Console.WriteLine("Lab Charges must be MORE than 0");
            }

            // Medicine Charges
            while (MedicineCharges <= 0)
            {
                Console.Write("Enter Medicine Chargers : ");
                if (!double.TryParse(Console.ReadLine(), out double medicineInput))
                {
                    Console.WriteLine("Please enter a valid number");
                    continue;
                }
                MedicineCharges = medicineInput;
                if (MedicineCharges <= 0) Console.WriteLine("Medicine Charges must be MORE than 0");
            }

            //Gross Amount Calculation
            GrossAmount = ConsultationFee + LabCharges + MedicineCharges;

            //Discount Calculation
            if (HasInsurance == true)
            {
                DiscountAmount = GrossAmount * 0.10;
            }
            else
            {
                DiscountAmount = 0;
            }

            //Final Amount Payable Calculation
            FinalPayable = GrossAmount - DiscountAmount;

            Console.WriteLine($"\n\nGross Amount : {GrossAmount}");
            Console.WriteLine($"Discount Amount : {DiscountAmount}");
            Console.WriteLine($"Final Payable : {FinalPayable} \n\n");
            Console.WriteLine("=========================================================");
        }

        //View Bill
        public void ViewBill()
        {
            if (Id == "")
            {
                Console.WriteLine($"\nNo Bill Exists \n\n");
                Console.WriteLine("=========================================================");
            }
            else
            {
                Console.WriteLine("\n===== Bill Details =====");
                Console.WriteLine($"Bill ID: {Id}");
                Console.WriteLine($"Patient Name: {PatientName}");
                Console.WriteLine($"Insured: {(HasInsurance == true ? "Yes" : "No")}");
                Console.WriteLine($"Consultation Fee: {ConsultationFee}");
                Console.WriteLine($"Lab Charges: {LabCharges}");
                Console.WriteLine($"Medicine Charges: {MedicineCharges}");
                Console.WriteLine($"Gross Amount: {GrossAmount}");
                Console.WriteLine($"Discount Amount: {DiscountAmount}");
                Console.WriteLine($"Final Payable: {FinalPayable} \n\n");
                Console.WriteLine("=========================================================");
            }
        }

        // Delete Last Bill
        public void DeleteLastBill()
        {
            Id = "";
            PatientName = null;
            HasInsurance = null;
            ConsultationFee = 0;
            LabCharges = 0;
            MedicineCharges = 0;
            GrossAmount = null;
            DiscountAmount = null;
            FinalPayable = null;

            Console.WriteLine("\nLast bill has been deleted.\n\n");
            Console.WriteLine("=========================================================");
        }
    }
}
