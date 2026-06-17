using Confluent.Kafka;

public class PaymentConsumer : BackgroundService
{
    private readonly string _bootstrapServers;
    private readonly string _topic="payment-events";
    private readonly ILogger<PaymentConsumer> _logger;

    public PaymentConsumer(string bootstrapServers, ILogger<PaymentConsumer> logger)
    {
        _bootstrapServers = bootstrapServers;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return Task.Run(() =>
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = _bootstrapServers,
                GroupId = "cinemaabyss",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<Null, string>(config).Build();
            consumer.Subscribe(_topic);

            _logger.LogInformation("Консьюмер запущен и слушает топик: {Topic}", _topic);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = consumer.Consume(stoppingToken);
                    _logger.LogInformation("[КОНСЬЮМЕР] Получено событие: {Message}", consumeResult.Message.Value);
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при чтении из Kafka");
                }
            }

            consumer.Close();
        }, stoppingToken);
    }
}