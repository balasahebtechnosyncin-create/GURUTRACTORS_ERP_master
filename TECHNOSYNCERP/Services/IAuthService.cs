
public interface IAuthService
{
    Task<AuthModel> GetAuthForUserAsync(string userId);
    void ClearCache(string userId);
}
public class AuthModel
{
    public List<Dictionary<string, string>> MenuAuth { get; set; }
    public List<Dictionary<string, string>> BtnAuth { get; set; }
}


