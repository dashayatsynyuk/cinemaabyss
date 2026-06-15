using Confluent.Kafka;
using EventsService.Kafka;

var builder = WebApplication.CreateBuilder(args);

var kafkaBootstrapServers = Environment.GetEnvironmentVariable("KAFKA_BROKERS") ?? "kafka:9092";

var producerConfig = new ProducerConfig { BootstrapServers = kafkaBootstrapServers };
builder.Services.AddSingleton(new ProducerBuilder<Null, string>(producerConfig).Build());
builder.Services.AddSingleton<KafkaProducer>();
builder.Services.AddHttpLogging();

builder.Services.AddControllers();

builder.Services.AddHostedService(sp =>
    new UserConsumer(kafkaBootstrapServers, sp.GetRequiredService<ILogger<UserConsumer>>()));
builder.Services.AddHostedService(sp =>
    new MovieConsumer(kafkaBootstrapServers, sp.GetRequiredService<ILogger<MovieConsumer>>()));
builder.Services.AddHostedService(sp =>
    new PaymentConsumer(kafkaBootstrapServers, sp.GetRequiredService<ILogger<PaymentConsumer>>()));



var app = builder.Build(); 
app.UseHttpLogging();

app.MapControllers();

app.Run();


