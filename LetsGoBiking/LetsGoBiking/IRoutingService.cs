using System.ServiceModel;
using System.ServiceModel.Web;

namespace RoutingServer
{
    [ServiceContract]
    public interface IRoutingService
    {
        [OperationContract]
        [WebGet(
            UriTemplate = "/itinerary?origin={origin}&destination={destination}",
            ResponseFormat = WebMessageFormat.Json)]
        ItineraryResult GetItinerary(string origin, string destination);
    }
}
