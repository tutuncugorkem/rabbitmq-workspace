// See https://aka.ms/new-console-template for more information

using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var factory = new ConnectionFactory();
factory.Uri = new Uri("amqp://guest:guest@localhost:5672");
using var connection = factory.CreateConnection();
var channel    = connection.CreateModel();
// channel.QueueDeclare("hello-queue", durable: false, exclusive: false, autoDelete: false, arguments: null);
channel.BasicQos(0, 1, false);
var consumer = new EventingBasicConsumer(channel);
channel.BasicConsume(queue: "hello-queue", autoAck: false, consumer: consumer);
consumer.Received += (object sender, BasicDeliverEventArgs eventArgs) =>
{
    var message = System.Text.Encoding.UTF8.GetString(eventArgs.Body.ToArray());
    Console.WriteLine($"Received message: {message}");
    channel.BasicAck(eventArgs.DeliveryTag, false);
};
Console.ReadLine();