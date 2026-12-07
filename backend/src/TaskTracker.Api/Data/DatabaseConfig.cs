using Npgsql;

namespace TaskTracker.Api.Data;

public static class DatabaseConfig
{
    /// <summary>
    /// Connection string from ConnectionStrings:Default, or from a DATABASE_URL
    /// (postgres://user:pass@host:port/db, the format Render and Heroku provide).
    /// </summary>
    public static string Resolve(IConfiguration config)
    {
        var cs = config.GetConnectionString("Default");
        if (!string.IsNullOrWhiteSpace(cs)) return cs;

        var url = config["DATABASE_URL"];
        if (!string.IsNullOrWhiteSpace(url)) return FromUrl(url);

        throw new InvalidOperationException(
            "No database configured. Set ConnectionStrings__Default or DATABASE_URL.");
    }

    public static string FromUrl(string url)
    {
        var uri = new Uri(url);
        var userInfo = uri.UserInfo.Split(':', 2);
        return new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort ? 5432 : uri.Port,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
            SslMode = SslMode.Prefer,
        }.ConnectionString;
    }
}
