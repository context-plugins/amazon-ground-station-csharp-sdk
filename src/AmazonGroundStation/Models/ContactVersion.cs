using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGroundStation.Core.Extensions;
using AmazonGroundStation.Core.Models;
using AmazonGroundStation.Models.Enums;

namespace AmazonGroundStation.Models;

public record ContactVersion
{
    /// <summary>
    /// Version ID of a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versionId")]
    public int? VersionId { get; init; }

    /// <summary>
    /// Time the contact version was created in UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public string? Created { get; init; }

    /// <summary>
    /// Time the contact version was activated in UTC. A version is activated when it becomes the current active version of the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activated")]
    public string? Activated { get; init; }

    /// <summary>
    /// Time the contact version was superseded in UTC. A version is superseded when a newer version becomes active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("superseded")]
    public string? Superseded { get; init; }

    /// <summary>
    /// Time the contact version was last updated in UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdated")]
    public string? LastUpdated { get; init; }

    /// <summary>
    /// Status of the contact version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusContactVersion? Status { get; init; }

    /// <summary>
    /// List of failure codes for the contact version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureCodes")]
    public IReadOnlyList<FailureCode>? FailureCodes { get; init; }

    /// <summary>
    /// Failure message for the contact version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureMessage")]
    public string? FailureMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactVersion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VersionId.ValueEquals(other.VersionId)
            && Created.ValueEquals(other.Created)
            && Activated.ValueEquals(other.Activated)
            && Superseded.ValueEquals(other.Superseded)
            && LastUpdated.ValueEquals(other.LastUpdated)
            && Status.ValueEquals(other.Status)
            && FailureCodes.ValueEquals(other.FailureCodes)
            && FailureMessage.ValueEquals(other.FailureMessage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VersionId);
        hash.AddValue(Created);
        hash.AddValue(Activated);
        hash.AddValue(Superseded);
        hash.AddValue(LastUpdated);
        hash.AddValue(Status);
        hash.AddValue(FailureCodes);
        hash.AddValue(FailureMessage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
