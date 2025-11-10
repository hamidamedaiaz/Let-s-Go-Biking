using System;

namespace RoutingServer
{
    public class RoutingService : IRoutingService
    {
        public ItineraryResult GetItinerary(string origin, string destination)
        {
            // Simulation : ici tu mettras les appels JCDecaux et OpenRouteService plus tard
            Console.WriteLine($"Request received: {origin} → {destination}");

            return new ItineraryResult
            {
                Origin = origin,
                Destination = destination,
                Mode = "BIKE",
                DistanceKm = 4.2,
                DurationMin = 15,
                Instructions = new string[]
                {
                    "Walk to nearest JCDecaux station.",
                    "Pick up a bike.",
                    "Ride to destination area.",
                    "Drop the bike at the closest station.",
                    "Walk to final destination."
                }
            };
        }
    }
}
