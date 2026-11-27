namespace ConsoleApp3
{
    class Admin : Person
    {
        public Admin(string username, string password)
            : base(username, password)
        {
        }
        public override string GetRole()
        {
            return "admin";
        }
    }
}
