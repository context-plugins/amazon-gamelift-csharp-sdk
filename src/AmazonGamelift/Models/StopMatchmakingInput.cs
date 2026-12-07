using System;
using System.Text.Json.Serialization;
using AmazonGamelift.Core.Models;

namespace AmazonGamelift.Models;

public record StopMatchmakingInput
{
    /// <summary>
    /// A unique identifier for a matchmaking ticket.
    /// </summary>
    [JsonPropertyName("TicketId")]
    public required string TicketId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
