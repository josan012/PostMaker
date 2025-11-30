namespace Domain;

public class DatabaseOptions
{
    #if DEBUG
        public const string DatabaseConnectionString = @"Server=localhost,1433;Database=PostMaker;Integrated Security=False;User Id=sa;Password=Sb6aSj89;MultipleActiveResultSets=True";
    #endif
    #if RELEASE
            public const string DatabaseConnectionString = @"";
    #endif
}