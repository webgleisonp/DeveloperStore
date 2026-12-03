using DeveloperStore.Domain.Enums;

namespace DeveloperStore.Application.Usecases.Users;

public sealed record UserRequest(string Email, string UserName, string Password, NameRequest Name, AddressRequest Address, string Phone, Status Status, Role Role);