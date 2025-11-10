namespace RoutingServer
{
    public class ItineraryResult
    {
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string Mode { get; set; }
        public double DistanceKm { get; set; }
        public double DurationMin { get; set; }
        public string[] Instructions { get; set; }
    }
}
