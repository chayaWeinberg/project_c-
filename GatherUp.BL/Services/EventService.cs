using GatherUp.BL.Interfaces;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;
using GatherUp.Core.Exceptions;
using System.Collections.Generic;

namespace GatherUp.BL.Services
{
    public class EventService : IEventService
    {
        private readonly IRepository<GatherEvent> _eventRepository;

        public EventService(IRepository<GatherEvent> eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public GatherEvent GetEventById(int id)
        {
            var evt = _eventRepository.GetById(id);
            if (evt == null)
                throw new NotFoundException("Event", id);
            return evt;
        }

        public IEnumerable<GatherEvent> GetAllEvents()
        {
            return _eventRepository.GetAll();
        }

        public void AddEvent(GatherEvent eventToAdd)
        {
            _eventRepository.Add(eventToAdd);
        }

        public void UpdateEvent(GatherEvent eventToUpdate)
        {
            var existing = _eventRepository.GetById(eventToUpdate.Id);
            if (existing == null)
                throw new NotFoundException("Event", eventToUpdate.Id);
            _eventRepository.Update(eventToUpdate);
        }

        public void DeleteEvent(int id)
        {
            var existing = _eventRepository.GetById(id);
            if (existing == null)
                throw new NotFoundException("Event", id);
            _eventRepository.Delete(id);
        }
    }
}