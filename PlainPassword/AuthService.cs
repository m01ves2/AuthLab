namespace PlainPassword
{
    public class AuthService
    {
        private readonly UserRepository _repository;
        private readonly PasswordHasher _hasher;

        public AuthService(UserRepository repository, PasswordHasher hasher)
        {
            _repository = repository;
            _hasher = hasher;
        }

        public User Register(string login, string password)
        {
            if (_repository.Find(login) != null) {
                throw new InvalidOperationException("User already exists.");
            }

            var salt = _hasher.GenerateSalt();

            var user = new User
            {
                Login = login,
                Salt = salt,
                PasswordHash = _hasher.Hash(password, salt)
            };

            _repository.Add(user);
            return user;
        }


        public bool Login(string login, string password)
        {
            var user = _repository.Find(login);

            if (user == null) {
                return false;
            }

            return _hasher.Verify(password, user.Salt, user.PasswordHash);
        }
    }
}
