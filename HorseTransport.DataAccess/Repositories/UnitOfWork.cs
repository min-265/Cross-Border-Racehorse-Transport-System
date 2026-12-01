using HorseTransport.DataAccess.Context;
using HorseTransport.DataAccess.Entities;

namespace HorseTransport.DataAccess.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly HorseTransportDbContext _context;

    private IRepository<Role>? _roles;
    private IRepository<User>? _users;
    private IRepository<Horse>? _horses;
    private IRepository<Shipment>? _shipments;
    private IRepository<ShipmentHorse>? _shipmentHorses;
    private IRepository<ShipmentBookingRevision>? _shipmentBookingRevisions;
    private IRepository<Regulation>? _regulations;
    private IRepository<TransportDocument>? _transportDocuments;
    private IRepository<DocumentApproval>? _documentApprovals;

    public UnitOfWork(HorseTransportDbContext context)
    {
        _context = context;
    }

    public IRepository<Role> Roles => _roles ??= new Repository<Role>(_context);
    public IRepository<User> Users => _users ??= new Repository<User>(_context);
    public IRepository<Horse> Horses => _horses ??= new Repository<Horse>(_context);
    public IRepository<Shipment> Shipments => _shipments ??= new Repository<Shipment>(_context);
    public IRepository<ShipmentHorse> ShipmentHorses => _shipmentHorses ??= new Repository<ShipmentHorse>(_context);
    public IRepository<ShipmentBookingRevision> ShipmentBookingRevisions => _shipmentBookingRevisions ??= new Repository<ShipmentBookingRevision>(_context);
    public IRepository<Regulation> Regulations => _regulations ??= new Repository<Regulation>(_context);
    public IRepository<TransportDocument> TransportDocuments => _transportDocuments ??= new Repository<TransportDocument>(_context);
    public IRepository<DocumentApproval> DocumentApprovals => _documentApprovals ??= new Repository<DocumentApproval>(_context);

    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public int Complete()
    {
        return _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
