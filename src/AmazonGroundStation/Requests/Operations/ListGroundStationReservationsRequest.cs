using System.Collections.Generic;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Requests.Operations;

/// <summary>
/// The inputs of the ListGroundStationReservations operation.
/// </summary>
public sealed record ListGroundStationReservationsRequest
{
    /// <summary>
    /// ID of a ground station.
    /// </summary>
    public required string GroundStationId { get; init; }

    /// <summary>
    /// Start time of the reservation window in UTC.
    /// </summary>
    public required string StartTime { get; init; }

    /// <summary>
    /// End time of the reservation window in UTC.
    /// </summary>
    public required string EndTime { get; init; }

    /// <summary>
    /// Types of reservations to filter by.
    /// </summary>
    public IReadOnlyList<ReservationTypeListGroundStationReservations>? ReservationTypes { get; init; }

    /// <summary>
    /// Maximum number of ground station reservations returned.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Next token returned in the request of a previous ListGroundStationReservations call. Used to get the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
