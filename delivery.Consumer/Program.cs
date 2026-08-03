using delivery.Consumer;
using delivery.Consumer.Configuracion;
using delivery.Consumer.Servicios;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<KafkaSettings>(
    builder.Configuration.GetSection("Kafka"));

builder.Services.AddSingleton<KafkaConsumerService>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();