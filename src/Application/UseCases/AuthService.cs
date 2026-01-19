public class AuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<string> RegisterAsync(string email, string password)
    {
        var existingUser = await _userRepository.GetByEmailAsync(email);
        if (existingUser != null)
            throw new InvalidOperationException("Email already exists.");
        var passwordHash = _passwordHasher.Hash(password);
        var user = new Users(email, passwordHash);
        await _userRepository.AddAsync(user);

        return _jwtTokenService.GenerateToken(user);
    }

    public async Task<string> LoginAsync(string email, string password)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        Console.WriteLine("Fetched user: " + (user != null ? user.Email : "null"));
        if (user == null || !_passwordHasher.Verify(user.PasswordHash, password))
            throw new UnauthorizedAccessException("Invalid credentials.");

        return _jwtTokenService.GenerateToken(user);
    }
}