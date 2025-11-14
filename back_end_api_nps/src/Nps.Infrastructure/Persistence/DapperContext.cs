using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace Nps.Infrastructure.Persistence
{
    public class DapperContext
    {

        private readonly IConfiguration _config;

        public DapperContext(IConfiguration config)
        {
            _config = config;
        }

        public SqlConnection CreateConnection()
            => new SqlConnection(_config.GetConnectionString("DefaultConnection"));
    }
}