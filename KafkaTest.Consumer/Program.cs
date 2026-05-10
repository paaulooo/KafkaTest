using System.Text.Json;
using Confluent.Kafka;
using Confluent.Kafka.Admin;
using KafkaTest.Shared.Entities;
using KafkaTest.Shared.Utils;

var bootstrapServers = "localhost:9092";
await EnsureTopicExists(bootstrapServers, KafkaTopics.Orders);

var config = new ConsumerConfig
{
    BootstrapServers = bootstrapServers,
    GroupId = "test_consumer",
    AutoOffsetReset = AutoOffsetReset.Earliest, //Latest le apenas as msgs novas e Earliest para todas desde o começo
    EnableAutoCommit = false,
};

using var consumer = new ConsumerBuilder<string, string>(config).Build();

consumer.Subscribe(KafkaTopics.Orders);

Console.WriteLine("Consumer aguardando.. (CTRL + C para sair)");

var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
};

try
{
    while (!cts.IsCancellationRequested)
    {
        var result = consumer.Consume(TimeSpan.FromSeconds(1));
        if (result is null) continue;

        try
        {
            var order = JsonSerializer.Deserialize<OrderMessage>(result.Message.Value);
            
            Console.Write($"""
                                   Mensagem recebida!
                                   Produto:   {order.Product}
                                   Topic:  {KafkaTopics.Orders}
                                   Partition:  {result.Partition.Value}
                                   Offset:  {result.Offset.Value}      

                           """);
            
            consumer.Commit(result); // Confirma q a msg foi processada.
            
        }catch(JsonException ex)
        {
            Console.Write($"Erro ao desserializar: {ex.Message}");
            consumer.Commit(result); // mesmo que tenha erro faz um commit para nao travar o consumos das proximas msgs
        }
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine("\nConsumer encerrada");
}
finally{
    consumer.Close();
}

static async Task EnsureTopicExists(string bootstrapServers, string topic)
{
    var adminConfig = new AdminClientConfig
    {
        BootstrapServers = bootstrapServers
    };
    using var  adminClient = new AdminClientBuilder(adminConfig).Build();

    try
    {
        await adminClient.CreateTopicsAsync([
            new TopicSpecification
            {
                Name = topic,
                NumPartitions = 1,
                ReplicationFactor = 1,
            }
        ]);
        
        Console.WriteLine($"Topico {topic} criado");
    }
    catch (CreateTopicsException ex) when(ex.Results[0].Error.Code == ErrorCode.TopicAlreadyExists)
    {
        Console.WriteLine($"Topico {topic} existe");
    }
}
