using System;
using System.Text;
using RabbitMQ.Client;

namespace ProductorAlertas
{
    class Program
    {
        static void Main(string[] args)
        {
            // Configuración de la conexión apuntando a tu entorno dev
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
                Console.WriteLine("=== SISTEMA DE ALERTAS INICIADO ===");

                // 1. Mensaje Direct (Solo va a q.seguridad.wazuh)
                string msgDirect = "[DIRECT] Alerta Wazuh: Múltiples intentos de login fallidos en Servidor 1.";
                var bodyDirect = Encoding.UTF8.GetBytes(msgDirect);
                channel.BasicPublish(exchange: "alertas.direct", routingKey: "alerta.wazuh", basicProperties: null, body: bodyDirect);
                Console.WriteLine($" [x] Enviado Direct: {msgDirect}");

                // 2. Mensaje Fanout (Va a todas las colas conectadas, o sea q.auditoria.logs)
                string msgFanout = "[FANOUT] Log General: Actualización de políticas de firewall aplicada.";
                var bodyFanout = Encoding.UTF8.GetBytes(msgFanout);
                channel.BasicPublish(exchange: "alertas.fanout", routingKey: "", basicProperties: null, body: bodyFanout);
                Console.WriteLine($" [x] Enviado Fanout: {msgFanout}");

                // 3. Mensaje Topic (Va a q.amenazas.criticas porque coincide con *.critico.#)
                string msgTopic = "[TOPIC] Amenaza detectada: Ransomware.critico.CifradoIniciado";
                var bodyTopic = Encoding.UTF8.GetBytes(msgTopic);
                channel.BasicPublish(exchange: "alertas.topic", routingKey: "seguridad.critico.ransomware", basicProperties: null, body: bodyTopic);
                Console.WriteLine($" [x] Enviado Topic: {msgTopic}");
            }

            Console.WriteLine("\nPresiona [Enter] para salir...");
            Console.ReadLine();
        }
    }
}