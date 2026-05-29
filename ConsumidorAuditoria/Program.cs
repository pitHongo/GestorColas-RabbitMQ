using System;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ConsumidorAuditoria
{
    class Program
    {
        static void Main(string[] args)
        {
            var factory = new ConnectionFactory()
            {
                HostName = "localhost",
                VirtualHost = "dev",
                UserName = "guest",
                Password = "guest"
            };

            using (var connection = factory.CreateConnection())
            using (var channel = connection.CreateModel())
            {
                Console.WriteLine(" [*] Consumidor 1 (Auditoría y Wazuh) esperando alertas...");

                var consumer = new EventingBasicConsumer(channel);
                consumer.Received += (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    Console.WriteLine($" [!] Recibido desde {ea.RoutingKey}: {message}");
                };

                // Nos suscribimos a las dos colas
                channel.BasicConsume(queue: "q.seguridad.wazuh", autoAck: true, consumer: consumer);
                channel.BasicConsume(queue: "q.auditoria.logs", autoAck: true, consumer: consumer);

                Console.WriteLine(" Presiona [Enter] para salir.");
                Console.ReadLine();
            }
        }
    }
}