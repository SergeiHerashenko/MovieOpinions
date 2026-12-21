namespace Authorization.Application.Services.AccessServices.Models.Interfaces
{
    public interface IUserAccessDetails<TId> : IAccessDetails<TId>
    {
        public TId UserId { get; }
    }
}
