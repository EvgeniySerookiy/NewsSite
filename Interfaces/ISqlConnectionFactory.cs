using System.Data;

namespace NewsSite.Interfaces;

public interface ISqlConnectionFactory
{
    IDbConnection Connection();
}