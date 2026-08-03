using Confluent.Kafka;
using delivery.Shared.Models;
using System.Text.Json;

namespace delivery.Infraestructura.Kafka
{
    public class KafkaProducer
    {
        private readonly IProducer<Null, string> _producer;

        public KafkaProducer()
        {
            var config = new ProducerConfig
            {
                BootstrapServers = "localhost:9092"
            };

            _producer = new ProducerBuilder<Null, string>(config).Build();
        }

        public async Task EnviarPedido(Pedido pedido)
        {
            string json = JsonSerializer.Serialize(pedido);

            await _producer.ProduceAsync(
                "pedidos",
                new Message<Null, string>
                {
                    Value = json
                });
        }
    }
}