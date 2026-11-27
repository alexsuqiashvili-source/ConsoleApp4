using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ConsoleApp3
{
    class FileService
    {
        private string filePath = "users.txt";
        public List<Person> LoadUsers()
        {
            List<Person> users = new List<Person>();
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "");
                return users;
            }
            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (line.Trim() == "")
                {
                    continue; 
                }

                string[] parts = line.Split(';');

                if (parts.Length < 4)
                {
                    continue; 
                }

                if (parts[2] == "admin")
                {
                    users.Add(new Admin(parts[0], parts[1]));
                }
                else
                {
                    decimal balance = decimal.Parse(parts[3], CultureInfo.InvariantCulture);
                    users.Add(new Client(parts[0], parts[1], balance));
                }
            }

            return users;
        }
        public void SaveUsers(List<Person> users)
        {
            List<string> lines = new List<string>();

            foreach (Person user in users)
            {
                lines.Add(user.ToFileLine());
            }

            File.WriteAllLines(filePath, lines);
        }
    }
}
