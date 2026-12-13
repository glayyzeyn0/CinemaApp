using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL;

internal static class RepositoryFactory
{
    public static IMovieRepository CreateMovieRepository(StorageType storageType) =>
        storageType switch
        {
            StorageType.InMemory => new InMemoryMovieRepository(),
            StorageType.File => new FileMovieRepository(),
            _ => throw new ArgumentOutOfRangeException(nameof(storageType))
        };

    public static ISessionRepository CreateSessionRepository(StorageType storageType) =>
        storageType switch
        {
            StorageType.InMemory => new InMemorySessionRepository(),
            StorageType.File => new FileSessionRepository(),
            _ => throw new ArgumentOutOfRangeException(nameof(storageType))
        };

    public static ITicketRepository CreateTicketRepository(StorageType storageType) =>
        storageType switch
        {
            StorageType.InMemory => new InMemoryTicketRepository(),
            StorageType.File => new FileTicketRepository(),
            _ => throw new ArgumentOutOfRangeException(nameof(storageType))
        };
}