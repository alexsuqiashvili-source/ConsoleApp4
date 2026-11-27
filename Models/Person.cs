namespace ConsoleApp3
{
    class Person
    {
        private string username;
        private string password;
        public string Username
        {
            get { return username; }
            set { username = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        public Person(string username, string password)
        {
            this.username = username;
            this.password = password;
        }
        public virtual string GetRole()
        {
            return "person";
        }
        public virtual string ToFileLine()
        {
            return username + ";" + password + ";" + GetRole() + ";0";
        }
    }
}
