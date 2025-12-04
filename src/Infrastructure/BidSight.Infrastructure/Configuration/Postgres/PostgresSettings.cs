namespace BidSight.Infrastructure.Configuration;

public class PostgresSettings
{
    public string BIDSIGHTEVENTSTORE_USERNAME { get; set; } = string.Empty;
    public string BIDSIGHTEVENTSTORE_PASSWORD { get; set; } = string.Empty;
    public string BIDSIGHTEVENTSTORE_DATABASE { get; set; } = string.Empty;
    public string BIDSIGHTEVENTSTORE_HOST { get; set; } = string.Empty;
    public int BIDSIGHTEVENTSTORE_PORT { get; set; } = 5432;
    
    public string GetConnectionString()
    {
        return $"Host={BIDSIGHTEVENTSTORE_HOST};Port={BIDSIGHTEVENTSTORE_PORT};Database={BIDSIGHTEVENTSTORE_DATABASE};Username={BIDSIGHTEVENTSTORE_USERNAME};Password={BIDSIGHTEVENTSTORE_PASSWORD}";
    }
}