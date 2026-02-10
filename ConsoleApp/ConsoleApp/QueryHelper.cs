using ConsoleApp.Model;
using ConsoleApp.Model.Enum;
using ConsoleApp.OutputTypes;

namespace ConsoleApp;

public class QueryHelper : IQueryHelper
{
    /// <summary>
    /// Get Deliveries that has payed
    /// </summary>
    public IEnumerable<Delivery> Paid(IEnumerable<Delivery> deliveries)
    {
        return deliveries.Where(x => !string.IsNullOrEmpty(x.PaymentId));
    }

    /// <summary>
    /// Get Deliveries that now processing by system (not Canceled or Done)
    /// </summary>
    public IEnumerable<Delivery> NotFinished(IEnumerable<Delivery> deliveries)
    {
        return deliveries.Where(x => x.Status != DeliveryStatus.Cancelled && x.Status != DeliveryStatus.Done);
    }

    /// <summary>
    /// Get DeliveriesShortInfo from deliveries of specified client
    /// </summary>
    public IEnumerable<DeliveryShortInfo> DeliveryInfosByClient(IEnumerable<Delivery> deliveries, string clientId)
    {
        return deliveries
            .Where(x => x.ClientId == clientId)
            .Select(x => new DeliveryShortInfo
            {
                Id = x.Id,
                StartCity = x.Direction.Origin.City,
                EndCity = x.Direction.Destination.City,
                ClientId = x.ClientId,
                Type = x.Type,
                LoadingPeriod = x.LoadingPeriod,
                ArrivalPeriod = x.ArrivalPeriod,
                Status = x.Status,
                CargoType = x.CargoType
            });
    }

    /// <summary>
    /// Get first ten Deliveries that starts at specified city and have specified type
    /// </summary>
    public IEnumerable<Delivery> DeliveriesByCityAndType(IEnumerable<Delivery> deliveries, string cityName, DeliveryType type)
    {
        return deliveries
            .Where(x => x.Direction.Origin.City == cityName && x.Type == type)
            .Take(10);
    }

    /// <summary>
    /// Order deliveries by status, then by start of loading period
    /// </summary>
    public IEnumerable<Delivery> OrderByStatusThenByStartLoading(IEnumerable<Delivery> deliveries)
    {
        return deliveries
            .OrderBy(x => x.Status)
            .ThenBy(x => x.LoadingPeriod.Start);
    }

    /// <summary>
    /// Count unique cargo types
    /// </summary>
    public int CountUniqCargoTypes(IEnumerable<Delivery> deliveries)
    {
        return deliveries.Select(x => x.CargoType).Distinct().Count();
    }

    /// <summary>
    /// Group deliveries by status and count deliveries in each group
    /// </summary>
    public Dictionary<DeliveryStatus, int> CountsByDeliveryStatus(IEnumerable<Delivery> deliveries)
    {
        return deliveries
            .GroupBy(x => x.Status)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    /// <summary>
    /// Group deliveries by start-end city pairs and calculate average gap between end of loading period and start of arrival period (calculate in minutes)
    /// </summary>
        public IEnumerable<AverageGapsInfo> AverageTravelTimePerDirection(IEnumerable<Delivery> deliveries)
        {
        return new List<AverageGapsInfo>();
    }

    /// <summary>
    /// Paging helper
    /// </summary>
    public IEnumerable<TElement> Paging<TElement, TOrderingKey>(IEnumerable<TElement> elements,
        Func<TElement, TOrderingKey> ordering,
        Func<TElement, bool>? filter = null,
        int countOnPage = 100,
        int pageNumber = 1)
    {
        if (filter == null) return Enumerable.Empty<TElement>();

        return elements
            .Where(filter)
            .OrderBy(ordering)
            .Skip((pageNumber - 1) * countOnPage)
            .Take(countOnPage);
    }
}