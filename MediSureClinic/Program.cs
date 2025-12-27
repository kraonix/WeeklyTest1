namespace MediSureClinic
{
    /// <summary>
    /// Your application must be menu-driven and repeatedly show the menu until the user exits.
    /// Menu Options (must be numbered exactly):
    /// 	1. Create New Bill (Enter Patient Details)
    /// 	2. View Last Bill
    /// 	3. Clear Last Bill
    /// 	4. Exit
    /// </summary>
    public class Program
    {
        public static void Main(string[] args)
        {
            PatientBill p = new PatientBill();
            int choice = 0;
            do
            {
                Console.WriteLine("\n\n================ MediSure Clinic Billing ================");
                Console.WriteLine("1. Create new Bill");
                Console.WriteLine("2. View Last Bill");
                Console.WriteLine("3. Clear Last Bill");
                Console.WriteLine("4. Exit");

                Console.Write("\nEnter your choice: ");
                choice = int.Parse(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        p.Register();
                        break;
                    case 2:
                        p.ViewBill();
                        break;
                    case 3:
                        p.DeleteLastBill();
                        break;
                    case 4:
                        choice = 0;
                        break;
                    default:
                        Console.WriteLine("\nPlease select from Option 1-4 Only !\n");
                        break;
                }
            } while (choice != 0);
        }
    }
}