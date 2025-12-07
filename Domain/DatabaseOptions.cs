namespace Domain;

public class DatabaseOptions
{
    #if DEBUG
        public const string DatabaseConnectionString = @"Data Source=WINDOWS;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;";
    #endif
    #if RELEASE
            public const string DatabaseConnectionString = @"";
    #endif
}