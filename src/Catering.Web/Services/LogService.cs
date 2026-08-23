using Catering.Web.Data;
using Catering.Web.Models;

namespace Catering.Web.Services
{
    public class LogService
    {
        private readonly AppDbContext _context;

        public LogService(AppDbContext context)
        {
            _context = context;
        }

        public void AddLog(
            int? userId,
            string action,
            string description,
            string level = "Info")
        {
            try
            {
                var log = new SystemLog
                {
                    UserId = userId,
                    Action = action,
                    Description = description,
                    Level = level,
                    CreatedAt = DateTime.Now
                };

                _context.SystemLogs.Add(log);

                _context.SaveChanges();
            }
            catch
            {
                // Log yüzünden ödeme akışı patlamasın
            }
        }
    }
}