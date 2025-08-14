namespace MISEv2MinTests
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                await RunTestAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        static async Task RunTestAsync()
        {
            var jwtToken = string.Empty;
            var validator = new MiseTokenValidator();
            var claims = await validator.AuthenticateTokenAsync(jwtToken, default);
            Console.WriteLine($"result: {claims?.Claims.Count()} claims");
            Console.WriteLine();
        }
    }
}
