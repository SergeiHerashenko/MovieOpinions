using Authorization.Application.Services.AccessServices.Models.Interfaces;

namespace Authorization.Application.Services.AccessServices.Models
{
    public sealed class NoAccessDetails<TId> : IAccessDetails<TId>
    {
        public static NoAccessDetails<TId> Instance { get; } = new();

        private NoAccessDetails() { }
    }
}
