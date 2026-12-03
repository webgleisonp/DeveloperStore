using DeveloperStore.Domain.Shared;

namespace DeveloperStore.Application.Abstractions;

public interface IValidatableRequest
{
    Result IsValid();
}