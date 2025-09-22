namespace CodeChallenge.Extensions.Interfaces
{
    public interface ISecretProvider
    {
        Task<string> GetSecretAsync(string secretName);
    }
}
