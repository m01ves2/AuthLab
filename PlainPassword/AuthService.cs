namespace PlainPassword
{
    public class AuthService
    {
        private readonly UserRepository _repository;

        public AuthService(UserRepository repository)
        {
            _repository = repository;
        }

        public void Register(string login, string password)
        {
            var user = new User
            {
                Login = login,
                Password = password
            };

            _repository.Add(user);
        }


        public bool Login(string login, string password)
        {
            var user = _repository.Find(login);

            if (user == null) {
                return false;
            }

            return user.Password == password;
        }
    }
}
