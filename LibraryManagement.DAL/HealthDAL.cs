using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.DAL.Entities;

namespace LibraryManagement.DAL
{
    public class HealthDAL
    {
        private readonly LibraryDbContext _context;
        // Inject the LibraryDbContext instead of the old DatabaseConnection
        public HealthDAL(LibraryDbContext context)
        {
            _context = context;
        }
        public async Task<(bool IsHealth, string Message)> CheckDatabaseHealthAsync()
        {
            try
            {
                // 1. Basic connection check with the database
                bool canConnect = await _context.Database.CanConnectAsync();

                if (!canConnect)
                {
                    return (false, "فشل الاتصال بقاعدة البيانات.");
                }
                return (true, "قاعدة البيانات تعمل بكفاءة عالية ومنتظمة عبر EF Core!");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
