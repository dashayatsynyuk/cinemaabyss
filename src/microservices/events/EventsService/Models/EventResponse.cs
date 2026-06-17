namespace EventsService.Models
{
    public class EventResponse
    {
        public string Status { get; set; }
        public int Partition { get; set; }
        public long Offset { get; set; }
        public KafkaEvent  Event {  get; set; }
    }

    public class KafkaEvent
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public DateTime Timestamp { get; set; }
        public object Payload { get; set; }
    }
}
