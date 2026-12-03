namespace DeveloperStore.Application.Usecases.Users;

public sealed record AddressRequest(string City, string Street, int Number, string PostCode, string? Latitude, string? Longitude);