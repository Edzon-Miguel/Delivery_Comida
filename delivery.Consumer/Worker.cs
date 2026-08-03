using delivery.Consumer.Servicios;

namespace delivery.Consumer
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;

        private readonly KafkaConsumerService _consumer;

        public Worker(
            ILogger<Worker> logger,
            KafkaConsumerService consumer)
        {
            _logger = logger;
            _consumer = consumer;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var mensaje = _consumer.Consumir();

                _logger.LogInformation(mensaje);

                await Task.Delay(500, stoppingToken);
            }
        }
    }
}