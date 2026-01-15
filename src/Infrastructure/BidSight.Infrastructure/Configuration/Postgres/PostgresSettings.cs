using Microsoft.Extensions.Configuration;

namespace BidSight.Infrastructure.Configuration;

public class PostgresSettings
{
    [ConfigurationKeyName("BIDSIGHTEVENTSTORE_USERNAME")]
    public string Username { get; init; } = string.Empty;
    [ConfigurationKeyName("BIDSIGHTEVENTSTORE_PASSWORD")]
    public string Password { get; init; } = string.Empty;
    [ConfigurationKeyName("BIDSIGHTREADMODEL_DATABASE")]
    public string ReadDataBase { get; init; } = string.Empty;
    [ConfigurationKeyName("BIDSIGHTEVENTSTORE_DATABASE")]
    public string Database { get; init; } = string.Empty;
    [ConfigurationKeyName("BIDSIGHTEVENTSTORE_HOST")]
    public string Host { get; init; } = string.Empty;
    [ConfigurationKeyName("BIDSIGHTEVENTSTORE_PORT")]
    public int Port { get; init; } = 5432;
    
    public string GetConnectionString()
    {
        return $"Host={Host};Port={Port};Database={Database};Username={Username};Password={Password};Pooling=true;Minimum Pool Size=20;Maximum Pool Size=200;Connection Lifetime=0;Timeout=15;Command Timeout=30;Keepalive=30;";
    }
    
    public string GetConnectionStringForReadDb()
    {
        return $"Host={Host};Port={Port};Database={ReadDataBase};Username={Username};Password={Password}";
    }
}