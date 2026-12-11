using FluentEmail.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OutboxPattern.Infrastructure.Context;

namespace OutboxPattern.Infrastructure.BackgroundServices
{
    public class OrderOutboxBackgroundService : global::Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public OrderOutboxBackgroundService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using (var scoped = _serviceProvider.CreateScope())
            {
                var context = scoped.ServiceProvider.GetRequiredService<OutboxPatternDbContext>();
                var _fluentEmail = scoped.ServiceProvider.GetRequiredService<IFluentEmail>();

                //İşlem iptal edilmediği(uygulama kapatılmadığı) sürece!
                while (!stoppingToken.IsCancellationRequested)
                {
                    var outboxOrders = await context.OutboxOrders
                      .Where(x => !x.IsCompleted)
                      .OrderBy(x => x.CreateAt)
                      .ToListAsync(stoppingToken);

                    foreach (var item in outboxOrders)
                    {
                        try
                        {
                            if (item.TryCount >= 3)
                            {
                                item.IsCompleted = true;
                                item.UpdateDate = DateTimeOffset.UtcNow;
                                item.IsFailed = false;
                                item.SuccessMessage = "İşlem Deneme Sayısına ulaşıldığı için sonlandı!";

                                continue;
                            }

                            var order = await context.Orders.FirstOrDefaultAsync(x => x.Id == item.OrderId, stoppingToken);

                            if (order != null)
                            {
                                var resultSendMail = await _fluentEmail
                                                      .To(order.CustomerEmail)
                                                      .Subject("Sipariş Durumu")
                                                      .Body($"<h1>Sipraiş başarıyla oluşturuldu!</h1> Sipariş adı: {order.ProductName}")
                                                      .SendAsync(stoppingToken);

                                if (resultSendMail.Successful)
                                {
                                    item.IsCompleted = true;
                                    item.UpdateDate = DateTimeOffset.UtcNow;
                                    item.SuccessMessage = "Mail başarıyla gönderildi!";
                                }
                                else
                                {
                                    item.TryCount++;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            if (item.TryCount >= 3)
                            {
                                item.IsCompleted = true;
                                item.UpdateDate = DateTimeOffset.UtcNow;
                                item.IsFailed = true;
                                item.FailedMessage = ex.Message;
                            }
                            else
                            {
                                item.TryCount++;
                            }
                        }

                        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
                    }

                    await context.SaveChangesAsync(stoppingToken);

                    await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
                }
            }

        }
    }
}
