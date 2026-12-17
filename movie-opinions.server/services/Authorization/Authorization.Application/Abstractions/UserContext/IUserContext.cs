using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;

namespace Authorization.Application.Abstractions.UserContext
{
    public interface IUserContext
    {
        string GetIpAddress();

        DeviceInfo InfoDevice();

        string? GetLocation();

        Guid GetUserId();
    }
}
