using EventsService.Kafka;
using EventsService.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Confluent.Kafka.ConfigPropertyNames;

namespace EventsService.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventsController : ControllerBase
    {
        private readonly KafkaProducer _producer;

        public EventsController(KafkaProducer producer)
        {
            _producer = producer;
        }

        [HttpPost("user")]
        public async Task<ActionResult<EventResponse>> UsersEvent([FromBody] UserEvent user, CancellationToken cancellationToken)
        {
            var result = await _producer.SendToKafkaAsync("User", user, "user-events");
            return new ObjectResult(result) { StatusCode = StatusCodes.Status201Created };
        }

        [HttpPost("movie")]
        public async Task<ActionResult<EventResponse>> MovieEvent([FromBody] MovieEvent movie, CancellationToken cancellationToken)
        {
            var result = await _producer.SendToKafkaAsync("Movie", movie, "movie-events");
            return new ObjectResult(result) { StatusCode = StatusCodes.Status201Created };
        }

        [HttpPost("payment")]
        public async Task<ActionResult<EventResponse>> PaymentEvent([FromBody] PaymentEvent payment, CancellationToken cancellationToken)
        {
            var result = await _producer.SendToKafkaAsync("Payment", payment, "payment-events");
            return new ObjectResult(result) { StatusCode = StatusCodes.Status201Created };
        }

        [HttpGet("health")]
        public ActionResult Health()
        {
            return Ok( new { Status = true });
        }
    }
}
