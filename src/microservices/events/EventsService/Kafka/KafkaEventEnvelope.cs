namespace EventsService.Kafka
{
    public class KafkaEventEnvelope
    {
        private string EventType { get; set; }
        private object Payload { get; set; }

        public KafkaEventEnvelope(string eventType, object payload)
        {
            EventType = eventType;
            Payload = payload;
        }
    }
}
