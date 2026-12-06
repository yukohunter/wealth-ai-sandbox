using System.Data;

namespace WealthAiSandbox.Server.Interfaces.Repositories
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
