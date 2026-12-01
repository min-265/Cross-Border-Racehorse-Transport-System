using HorseTransport.DataAccess.Entities;

namespace HorseTransport.DataAccess.Repositories;

public interface IUnitOfWork : IDisposable
{
    IRepository<Role> Roles { get; }
    IRepository<User> Users { get; }
    IRepository<Horse> Horses { get; }
    IRepository<Shipment> Shipments { get; }
    IRepository<ShipmentHorse> ShipmentHorses { get; }
    IRepository<ShipmentBookingRevision> ShipmentBookingRevisions { get; }
    IRepository<Regulation> Regulations { get; }
    IRepository<TransportDocument> TransportDocuments { get; }
    IRepository<DocumentApproval> DocumentApprovals { get; }

    Task<int> CompleteAsync();
    int Complete();
}
