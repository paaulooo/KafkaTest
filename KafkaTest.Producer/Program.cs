using System.Text.Json;
using Confluent.Kafka;
using KafkaTest.Shared.Entities;
using KafkaTest.Shared.Utils;

var config = new ProducerConfig
{
    BootstrapServers = "localhost:9092",
    
    Acks = Acks.All,
    MessageSendMaxRetries = 5,
    RetryBackoffMs = 1000,
};

using var producer = new ProducerBuilder<string, string> (config).Build();

Console.WriteLine("Producer iniciado");

while (true)
{
    var input = Console.ReadLine();
    if (input == "exit")
    {
        break;
    }

    var order = new OrderMessage()
    {
        Product = $"Product {Random.Shared.Next(1, 100)}",
        Quantity = Random.Shared.Next(1, 100),
        Price = Math.Round(Random.Shared.NextDouble() * 500, 2),
    };

    var message = new Message<string, string>()
    {
        Key = order.Id.ToString(),
        Value = JsonSerializer.Serialize(order),
    };

    try
    {
        var result = await producer.ProduceAsync(KafkaTopics.Orders, message);

        Console.Write($"""
                               Mensagem enviada!
                               Produto:   {order.Product}
                               Topic:  {KafkaTopics.Orders}
                               Partition:  {result.Partition.Value}
                               Message:  {message.Value}
                               Offset:  {result.Offset.Value}      

                       """);
    }
    catch (ProduceException<string, string> e)
    {
        Console.Write($"Erro ao enviar: {e.Error.Reason}");
    }
}