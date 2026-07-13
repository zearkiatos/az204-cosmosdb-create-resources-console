using dotenv.net;

namespace Configuration
{
    public static class AppConfiguration
    {
        private static IDictionary<string, string> envVars = null;
        static AppConfiguration()
        {
            DotEnv.Load();
            envVars = DotEnv.Read();
        }

        public static string DocumentEndpoint => 
            envVars["DOCUMENT_ENDPOINT"] 
            ?? throw new InvalidOperationException("DOCUMENT_ENDPOINT environment variable is not set");

        public static string AccountKey => 
            envVars["ACCOUNT_KEY"] 
            ?? throw new InvalidOperationException("ACCOUNT_KEY environment variable is not set");

        public static string DatabaseName =>
            envVars["DATABASE_NAME"] 
            ?? throw new InvalidOperationException("DATABASE_NAME environment variable is not set");

        public static string ContainerName => 
            envVars["CONTAINER_NAME"] 
            ?? throw new InvalidOperationException("CONTAINER_NAME environment variable is not set");

        public static void ValidateConfiguration()
        {
            try
            {
                _ = DocumentEndpoint;
                _ = AccountKey;
                _ = DatabaseName;
                _ = ContainerName;
                Console.WriteLine("✓ Configuration validation passed");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"✗ Configuration validation failed: {ex.Message}");
                throw;
            }
        }
    }
}