using System;

namespace ConsoleApp3
{
    class Program
    {
        static void Main()
        {
            AtmService atm = new AtmService();
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine(" bankomati ");
                Console.WriteLine("1. registracia");
                Console.WriteLine("2. avtorizacia");
                Console.WriteLine("0. gamosvla");
                Console.Write("airchiet: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        atm.Register();
                        break;
                    case "2":
                        Person user = atm.Login();
                        if (user != null)
                        {
                            if (user.GetRole() == "admin")
                            {
                                AdminMenu(atm, user);
                            }
                            else
                            {
                                ClientMenu(atm, (Client)user);
                            }
                        }
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("naxvomdis!");
                        break;
                    default:
                        Console.WriteLine("arasworia archevani, scadet tavidan.");
                        break;
                }
            }
        }

        static void ClientMenu(AtmService atm, Client client)
        {
            bool loggedIn = true;

            while (loggedIn)
            {
                Console.WriteLine();
                Console.WriteLine(" Client menu ");
                Console.WriteLine("1. Balansis naxva");
                Console.WriteLine("2. Tanxis shetana");
                Console.WriteLine("3. Tanxis gatana");
                Console.WriteLine("4. Angarishis washla");
                Console.WriteLine("0. Gasvla");
                Console.Write("Airchiet: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        atm.ShowBalance(client);
                        break;
                    case "2":
                        atm.Deposit(client);
                        break;
                    case "3":
                        atm.Withdraw(client);
                        break;
                    case "4":
                        if (atm.DeleteAccount(client))
                        {
                            loggedIn = false; 
                        }
                        break;
                    case "0":
                        loggedIn = false;
                        break;
                    default:
                        Console.WriteLine("Arasworia archevani!");
                        break;
                }
            }
        }

        static void AdminMenu(AtmService atm, Person admin)
        {
            bool loggedIn = true;

            while (loggedIn)
            {
                Console.WriteLine();
                Console.WriteLine(" Admin menu ");
                Console.WriteLine("1. yvela momkmareblis naxva");
                Console.WriteLine("2. Momkmareblis washla");
                Console.WriteLine("0. Gasvla");
                Console.Write("Airchiet: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        atm.ShowAllUsers();
                        break;
                    case "2":
                        atm.DeleteUserByAdmin(admin);
                        break;
                    case "0":
                        loggedIn = false;
                        break;
                    default:
                        Console.WriteLine("Arasworia archevani!");
                        break;
                }
            }
        }
    }
}
