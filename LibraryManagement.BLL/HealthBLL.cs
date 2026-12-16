using LibraryManagement.DAL;
using System.Threading.Tasks;


namespace LibraryManagement.BLL
{
    public class HealthBLL
    {
        private readonly HealthDAL _healthDAL;
        public HealthBLL (HealthDAL healthDAL)
        {
            _healthDAL = healthDAL;
        }
        public async Task<(bool IsSuccess, string Message, string DbStatus)> GetSystemStatus()
        {
            var (isHealthy, message) = await _healthDAL.CheckDatabaseHealthAsync();

            if (isHealthy)
            {
                return (true, "Library Management API is running smoothly.", message);
            }

            return (false, "Library Management API is running, but DB check failed", message);
        }
    }
}
