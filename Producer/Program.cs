using RabbitMQ.Client;
using System.Text;

public class RabbitMqProducer
{
    public static async Task Main(string[] args)
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost",
            UserName = "admin",
            Password = "admin"
        };

        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();
        await channel.ExchangeDeclareAsync(exchange: "my_exchange", type: ExchangeType.Direct);
        await channel.QueueDeclareAsync(queue: "my_queue",
                             durable: false,
                             exclusive: false,
                             autoDelete: false,
                             arguments: null);
        await channel.QueueBindAsync(queue: "my_queue", exchange: "my_exchange", routingKey: null);

        Console.WriteLine(" Enter message to send:");
        string message = Console.ReadLine();
        var body = Encoding.UTF8.GetBytes(message);
        var props = new BasicProperties();

        await channel.BasicPublishAsync(
            "my_exchange",
            null,
            false,
            props,
            body
        );
    }
}