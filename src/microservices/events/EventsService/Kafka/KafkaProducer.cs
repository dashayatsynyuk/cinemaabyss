using Confluent.Kafka;
using EventsService.Models;
using System.Text.Json;

namespace EventsService.Kafka
{
    public class KafkaProducer
    {
        private readonly IProducer<Null, string> _producer;
        private readonly ILogger<KafkaProducer> _logger;

        public KafkaProducer(IProducer<Null, string> producer, ILogger<KafkaProducer> logger)
        {
            _producer = producer;
            _logger = logger;
        }

        public async Task<EventResponse> SendToKafkaAsync(string eventType, object payload, string topicName)
        {
            var envelope = new KafkaEventEnvelope(eventType, payload);
            var messageJson = JsonSerializer.Serialize(payload);

            try
            {
                var result = await _producer.ProduceAsync(topicName, new Message<Null, string> { Value = messageJson });
                _logger.LogInformation("[API] Событие {Type} отправлено в Kafka (Offset: {Offset})", eventType, result.Offset.Value);
                return new EventResponse
                {
                    Status = "success",
                    Partition = result.Partition.Value,
                    Offset = result.Offset.Value,
                    Event = new KafkaEvent
                    {
                        Id=result.Key?.ToString() ?? string.Empty,
                        Type=eventType,
                        Timestamp=DateTime.Now
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка отправки события {Type} в Kafka", eventType);
                return new EventResponse { Status = "Unsuccess"};
            }
        }
    }
}
