using Microsoft.Extensions.Configuration;

namespace BidSight.Infrastructure.Configuration;

public class PostgresSettings
{
    [ConfigurationKeyName("BIDSIGHTEVENTSTORE_USERNAME")]
    public string Username { get; set; } = string.Empty;
    [ConfigurationKeyName("BIDSIGHTEVENTSTORE_PASSWORD")]
    public string Password { get; set; } = string.Empty;
    [ConfigurationKeyName("BIDSIGHTREADMODEL_DATABASE")]
    public string ReadDataBase { get; set; } = string.Empty;
    [ConfigurationKeyName("BIDSIGHTEVENTSTORE_DATABASE")]
    public string Database { get; set; } = string.Empty;
    [ConfigurationKeyName("BIDSIGHTEVENTSTORE_HOST")]
    public string Host { get; set; } = string.Empty;
    [ConfigurationKeyName("BIDSIGHTEVENTSTORE_PORT")]
    public int Port { get; set; } = 5432;
    
    public string GetConnectionString()
    {
        return $"Host={Host};Port={Port};Database={Database};Username={Username};Password={Password}";
    }
    
    public string GetConnectionStringForReadDb()
    {
        return $"Host={Host};Port={Port};Database={ReadDataBase};Username={Username};Password={Password}";
    }
}