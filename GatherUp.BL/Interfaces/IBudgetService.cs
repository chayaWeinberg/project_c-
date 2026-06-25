using GatherUp.Core.DO;
using System.Collections.Generic;

namespace GatherUp.BL.Interfaces
{
    public interface IBudgetService
    {
        decimal GetCurrentBalance(int eventId);
        decimal GetTotalCollected(int eventId);
        decimal GetTotalOwed(int eventId);
        IEnumerable<VendorAllocation> GetVendorsWithDebt(int eventId);
        void AddVendor(int eventId, VendorAllocation vendor);
        void AddReceipt(int eventId, int vendorId, ReceiptDetails receipt);
        IEnumerable<VendorAllocation> GetAllVendors(int eventId);
    }
}