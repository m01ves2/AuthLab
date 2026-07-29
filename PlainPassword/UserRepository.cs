namespace PlainPassword
{
    public class UserRepository
    {
        private readonly List<User> _users = new();

        public void Add(User user)
        {
            _users.Add(user);
        }

        public User? Find(string login)
        {
            return _users.FirstOrDefault(x => x.Login == login);
        }

        public void PrintUsers()
        {
            Console.WriteLine("Repository: ");
            foreach (var item in _users) {
                Console.WriteLine("Login: " + item.Login);
                Console.WriteLine("PasswordHash: " + item.PasswordHash);
            }
        }
    }
}
