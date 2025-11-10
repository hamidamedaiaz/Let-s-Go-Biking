using System;
using System.ServiceModel;
using System.ServiceModel.Description;

namespace RoutingServer
{
    class Program
    {
        static void Main(string[] args)
        {
            Uri baseAddress = new Uri("http://localhost:8080/RoutingServer");

            using (ServiceHost host = new ServiceHost(typeof(RoutingService), baseAddress))
            {
                // Ajout d’un endpoint REST
                var endpoint = host.AddServiceEndpoint(
                    typeof(IRoutingService),
                    new WebHttpBinding(),
                    ""
                );

                // Activation du comportement Web (REST + JSON)
                endpoint.EndpointBehaviors.Add(new WebHttpBehavior());

                // Démarrage
                host.Open();
                Console.WriteLine("🚀 RoutingServer REST is running at " + baseAddress);
                Console.WriteLine("Press ENTER to exit...");
                Console.ReadLine();
            }
        }
    }
}
