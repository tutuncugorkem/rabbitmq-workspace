// See https://aka.ms/new-console-template for more information

using RabbitMQ.Client;

var factory = new ConnectionFactory();
factory.Uri = new Uri("amqp://guest:guest@localhost:5672");
using var connection = factory.CreateConnection();
var channel    = connection.CreateModel();
channel.QueueDeclare("hello-queue", durable: false, exclusive: false, autoDelete: false, arguments: null);

Enumerable.Range(1, 50).ToList().ForEach(x =>
{
    string message = $"Message {x}";
    var messageBody = System.Text.Encoding.UTF8.GetBytes(message);
    channel.BasicPublish(string.Empty, "hello-queue", null, messageBody);
    Console.WriteLine($"Message sent: {message}");
});
