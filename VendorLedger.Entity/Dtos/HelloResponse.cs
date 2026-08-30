namespace VendorLedger.Entity.Dtos;

/// <summary>Response body for the hello connectivity probe.</summary>
public sealed record HelloResponse(string Message, DateTimeOffset ServerTimeUtc);
