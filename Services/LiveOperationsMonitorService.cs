using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.SignalR;
using Glory77.Data;
using Glory77.Hubs;

namespace Glory77.Services
{
    public class LiveOperationsMonitorService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IHubContext<MonitoringHub> _hubContext;
        private DateTime _lastCheckUtc = DateTime.UtcNow.AddSeconds(-10);

        public LiveOperationsMonitorService(IServiceProvider serviceProvider, IHubContext<MonitoringHub> hubContext)
        {
            _serviceProvider = serviceProvider;
            _hubContext = hubContext;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    var newOps = await db.LiveOperations
                        .Where(o => o.CreatedAt > _lastCheckUtc)
                        .OrderBy(o => o.CreatedAt)
                        .Select(o => new
                        {
                            id = o.Id,
                            service_name = o.ServiceName,
                            phone = o.Phone,
                            amount = o.Amount,
                            status = o.Status,
                            provider = o.Provider,
                            robot_code = o.RobotCode,
                            time = o.CreatedAt
                        })
                        .ToListAsync(stoppingToken);

                    if (newOps.Count > 0)
                    {
                        _lastCheckUtc = newOps.Max(o => o.time);
                        await _hubContext.Clients.All.SendAsync("LiveOperationsUpdated", newOps, stoppingToken);
                    }
                }
                catch
                {
                    // swallow errors to keep the service running, consider logging
                }

                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
        }
    }
}