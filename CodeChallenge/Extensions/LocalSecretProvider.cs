using CodeChallenge.Extensions.Interfaces;

namespace CodeChallenge.Extensions
{
    public class LocalSecretProvider : ISecretProvider
    {
        public Task<string> GetSecretAsync(string secretName)
        {
            return Task.FromResult(secretName);
        }
    }
}
