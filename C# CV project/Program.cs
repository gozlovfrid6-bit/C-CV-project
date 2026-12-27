namespace C__CV_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Database db = FileService.Load();

            while (true)
            {
                try
                {
                    Console.WriteLine("\n1-Giris  2-Qeydiyyat  0-Cixis");
                    int choice = InputHelper.ReadInt("Secim: ", 0, 2);

                    if (choice == 0)
                    {
                        LogService.Write("Proqramdan cixildi");
                        break;
                    }

                    if (choice == 2)
                    {
                        AuthService.Register(db);
                        continue;
                    }

                    User? user = AuthService.Login(db);

                    if (user == null)
                        continue;

                    if (user.Role == UserRole.Worker)
                        WorkerMenu.Show(db, (Worker)user);
                    else
                        EmployerMenu.Show(db, (Employer)user);
                }
                catch (Exception ex)
                {
                    LogService.Write("Xeta: " + ex.Message);
                    Console.WriteLine("Xeta bas verdi: " + ex.Message);
                }
            }

        }
    }
}
