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
    }
}
