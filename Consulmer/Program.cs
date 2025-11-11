using RabbitMQ.Client;
using RabbitMQ.Client.Events;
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
        await channel.QueueDeclareAsync(queue: "my_queue",
                             durable: false,
                             exclusive: false,
                             autoDelete: false,
                             arguments: null);
        Console.WriteLine(" [*] Waiting for messages. To exit press CTRL+C");

        var consulmer = new AsyncEventingBasicConsumer(channel);
        consulmer.ReceivedAsync += async (ch, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            Console.WriteLine(" [x] Received {0}", message);
        };
        await channel.BasicConsumeAsync(queue: "my_queue",
                             autoAck: true,
                             consumer: consulmer);
        Console.WriteLine(" Press [enter] to exit.");
        Console.ReadLine();
    }
}