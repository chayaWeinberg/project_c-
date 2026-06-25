using GatherUp.Core.DO;
using System.Collections.Generic;

namespace GatherUp.BL.Interfaces
{
    public interface IEventService
    {
        GatherEvent GetEventById(int id);
        IEnumerable<GatherEvent> GetAllEvents();
        void AddEvent(GatherEvent eventToAdd);
        void UpdateEvent(GatherEvent eventToUpdate);
        void DeleteEvent(int id);
    }
}