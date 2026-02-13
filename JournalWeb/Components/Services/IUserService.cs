namespace JournalWeb.Components.Services;

public interface IUserService {
    Task<string?> GetUserIdAsync();
}