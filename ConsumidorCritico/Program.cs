using System;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ConsumidorCritico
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
                Console.WriteLine(" [*] Consumidor 2 (ALERTAS CRÍTICAS) en línea...");

                var consumer = new EventingBasicConsumer(channel);
                consumer.Received += (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    Console.ForegroundColor = ConsoleColor.Red; // Le ponemos color rojo para que se vea más bacán en la consola
                    Console.WriteLine($" [!!!] ALERTA ROJA recibida: {message}");
                    Console.ResetColor();
                };

                // Nos suscribimos a la cola de alta prioridad y de auditoría
                channel.BasicConsume(queue: "q.amenazas.criticas", autoAck: true, consumer: consumer);
                channel.BasicConsume(queue: "q.auditoria.logs", autoAck: true, consumer: consumer);

                Console.WriteLine(" Presiona [Enter] para salir.");
                Console.ReadLine();
            }
        }
    }
}