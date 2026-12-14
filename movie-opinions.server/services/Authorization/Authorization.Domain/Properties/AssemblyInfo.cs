using System.Runtime.CompilerServices;

// Надає збірці доменних тестів доступ до internal-членів.
// (Grants the domain test assembly access to internal members.)
[assembly: InternalsVisibleTo("Authorization.Domain.UnitTests")]
