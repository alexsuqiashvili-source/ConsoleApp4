using System;
using System.Collections.Generic;

namespace ConsoleApp3
{
    class AtmService
    {
        private FileService fileService = new FileService();
        private List<Person> users;

        public AtmService()
        {
            users = fileService.LoadUsers();
        }
        private Person FindUser(string username)
        {
            foreach (Person user in users)
            {
                if (user.Username == username)
                {
                    return user;
                }
            }
            return null;
        }
        private decimal ReadAmount()
        {
            decimal amount;
            Console.Write("Sheiyvanet tanxa: ");
            string input = Console.ReadLine();

            if (!decimal.TryParse(input, out amount))
            {
                Console.WriteLine("Arasworia shetana! Sheiyvanet ricxvi.");
                return -1;
            }
            return amount;
        }
        public void Register()
        {
            Console.Write("Sheiyvanet saxeli: ");
            string username = Console.ReadLine();

            if (username == null || username.Trim() == "")
            {
                Console.WriteLine("Saxeli ar sheizleba iyos carieli!");
                return;
            }

            if (username.Contains(";"))
            {
                Console.WriteLine("Saxelshi ';' simbolo akrdzalulia!");
                return;
            }

            if (FindUser(username) != null)
            {
                Console.WriteLine("aseti momkmarebeli ukve arsebobs!");
                return;
            }

            Console.Write("Sheiyvanet paroli: ");
            string password = Console.ReadLine();

            if (password == null || password.Length < 4 || password.Contains(";"))
            {
                Console.WriteLine("Paroli unda Seicavdes minimum 4 simbolos da ';'-s ar unda Seicavdes!");
                return;
            }

            Console.WriteLine("Airchiet roli: 1 - client, 2 - admin");
            string roleChoice = Console.ReadLine();

            if (roleChoice == "2")
            {
                users.Add(new Admin(username, password));
            }
            else
            {
                users.Add(new Client(username, password, 0));
            }

            fileService.SaveUsers(users);
            Console.WriteLine("Registracia warmatebit dasrulda!");
        }
        public Person Login()
        {
            Console.Write("Saxeli: ");
            string username = Console.ReadLine();
            Console.Write("Paroli: ");
            string password = Console.ReadLine();

            Person user = FindUser(username);

            if (user == null || user.Password != password)
            {
                Console.WriteLine("Saxeli an paroli arasworia!");
                return null;
            }

            Console.WriteLine("Mogesalmebit, " + user.Username + "!");
            return user;
        }
        public void ShowBalance(Client client)
        {
            Console.WriteLine("Tqveni balansia: " + client.Balance + " lari");
        }

        public void Deposit(Client client)
        {
            decimal amount = ReadAmount();
            if (amount == -1)
            {
                return;
            }

            if (client.Deposit(amount))
            {
                fileService.SaveUsers(users);
                Console.WriteLine("Tanxa warmatebit shevida. Axali balansi: " + client.Balance);
            }
            else
            {
                Console.WriteLine("Tanxa unda iyos 0-ze meti!");
            }
        }
        public void Withdraw(Client client)
        {
            decimal amount = ReadAmount();
            if (amount == -1)
            {
                return;
            }

            if (client.Withdraw(amount))
            {
                fileService.SaveUsers(users);
                Console.WriteLine("Tanxa gatanilia. Axali balansi: " + client.Balance);
            }
            else
            {
                Console.WriteLine("Gatana ver moxerxda! Arasakmarisi balansi an arasworia tanxa.");
            }
        }
        public bool DeleteAccount(Person user)
        {
            Console.Write("Dainamdvilebuli xar? (diax/ara): ");
            string answer = Console.ReadLine();

            if (answer == "diax")
            {
                users.Remove(user);
                fileService.SaveUsers(users);
                Console.WriteLine("Angarishi washlilia.");
                return true;
            }

            Console.WriteLine("Washla gauqmda.");
            return false;
        }
        public void ShowAllUsers()
        {
            Console.WriteLine(" yvela momkmarebeli ");
            for (int i = 0; i < users.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + users[i].Username + " (" + users[i].GetRole() + ")");
            }
        }
        public void DeleteUserByAdmin(Person admin)
        {
            Console.Write("Sheiyvanet washlis saxeli: ");
            string username = Console.ReadLine();

            Person user = FindUser(username);

            if (user == null)
            {
                Console.WriteLine("Aseti momkmarebeli ver moidzebna!");
                return;
            }

            if (user == admin)
            {
                Console.WriteLine("Tavis washla admins ar sheuzlia!");
                return;
            }

            users.Remove(user);
            fileService.SaveUsers(users);
            Console.WriteLine("Momkmarebeli washlilia.");
        }
    }
}
