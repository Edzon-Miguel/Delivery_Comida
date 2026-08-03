using Confluent.Kafka;
using delivery.Consumer.Configuracion;

using Microsoft.Extensions.Options;

namespace delivery.Consumer.Servicios
{
    public class KafkaConsumerService
    {
        private readonly KafkaSettings _settings;

        public KafkaConsumerService(IOptions<KafkaSettings> settings)
        {
            _settings = settings.Value;
        }

        public string Consumir()
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = _settings.BootstrapServers,
                GroupId = _settings.GroupId,
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer =
                new ConsumerBuilder<Ignore, string>(config).Build();

            consumer.Subscribe(_settings.Topic);

            var resultado = consumer.Consume();

            return resultado.Message.Value;
        }
    }
}