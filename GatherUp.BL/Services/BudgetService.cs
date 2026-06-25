using GatherUp.BL.Interfaces;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;
using GatherUp.Core.Exceptions;
using System.Linq;


namespace GatherUp.BL.Services
{
    
    public class BudgetService : IBudgetService
    {
        private readonly IRepository<GatherEvent> _eventRepository;
        private readonly IRepository<Participant> _participantRepository;
        private readonly IRepository<VendorAllocation> _vendorRepository;
        public BudgetService(
           IRepository<GatherEvent> eventRepository,
           IRepository<Participant> participantRepository,
           IRepository<VendorAllocation> vendorRepository)
        {
            _eventRepository = eventRepository;
            _participantRepository = participantRepository;
            _vendorRepository = vendorRepository;
        }
        public decimal GetCurrentBalance(int eventId)
        {
            return GetTotalCollected(eventId) - GetTotalOwed(eventId);
        }
        public decimal GetTotalCollected(int eventId) {
            var eventData = _eventRepository.GetById(eventId);
            if (eventData == null)
            {
                return 0;
            }
            return eventData.ParticipantIds
                .Select(id => _participantRepository.GetById(id))
                .Where(p => p != null && p.HasPaid)
                .Sum(p => p.AmountContributed);
        }
        public decimal GetTotalOwed(int eventId)
        {
            var eventData = _eventRepository.GetById(eventId);

            if (eventData == null)
                return 0;

            return eventData.Vendors
                .Sum(v => v.AmountOwed);
        }
        public System.Collections.Generic.IEnumerable<VendorAllocation> GetVendorsWithDebt(int eventId)
        {
            var eventData = _eventRepository.GetById(eventId);

            if (eventData == null)
                return System.Linq.Enumerable.Empty<VendorAllocation>();

            return eventData.Vendors
                .Where(v => v.AmountOwed > 0)
                .ToList();
        }

        public void AddVendor(int eventId, VendorAllocation vendor)
        {
            var eventData = _eventRepository.GetById(eventId);
            if (eventData == null)
                throw new NotFoundException("Event", eventId);

            vendor.Id = eventData.Vendors.Any() ? eventData.Vendors.Max(v => v.Id) + 1 : 1;
            eventData.Vendors.Add(vendor);
            _eventRepository.Update(eventData);
        }

        public void AddReceipt(int eventId, int vendorId, ReceiptDetails receipt)
        {
            var eventData = _eventRepository.GetById(eventId);
            if (eventData == null)
                throw new NotFoundException("Event", eventId);

            var vendor = eventData.Vendors.FirstOrDefault(v => v.Id == vendorId);
            if (vendor == null)
                throw new NotFoundException("Vendor", vendorId);

            var existing = vendor.Receipts.FirstOrDefault(r => r.ReceiptNumber == receipt.ReceiptNumber);
            if (existing != null)
                throw new LockedReceiptException(receipt.ReceiptNumber);

            vendor.Receipts.Add(receipt);
            vendor.HasReceipt = true;
            _eventRepository.Update(eventData);
        }

        public System.Collections.Generic.IEnumerable<VendorAllocation> GetAllVendors(int eventId)
        {
            var eventData = _eventRepository.GetById(eventId);
            if (eventData == null)
                throw new NotFoundException("Event", eventId);
            return eventData.Vendors;
        }
    }
}
