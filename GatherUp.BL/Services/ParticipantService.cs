using GatherUp.BL.Interfaces;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;
using GatherUp.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.BL.Services
{
    public class ParticipantService : IParticipantService
    {
        private readonly IRepository<Participant> _participantRepository;
        private readonly IRepository<GatherEvent> _eventRepository;

        public ParticipantService(
            IRepository<Participant> participantRepository,
            IRepository<GatherEvent> eventRepository)
        {
            _participantRepository = participantRepository;
            _eventRepository = eventRepository;
        }
        public void AddParticipantToEvent(int eventId, Participant participant)
        {
            var eventToUpdate = _eventRepository.GetById(eventId);

            if (eventToUpdate == null)
                throw new NotFoundException("Event", eventId);

            participant.Id = participant.Id == 0 ? GetNextParticipantId() : participant.Id;
            _participantRepository.Add(participant);

            eventToUpdate.ParticipantIds.Add(participant.Id);
            _eventRepository.Update(eventToUpdate);
        }
        public void UpdateAttendance(int participantId, bool? isAttending)
        {
            var participant = _participantRepository.GetById(participantId);

            if (participant == null)
                throw new NotFoundException("Participant", participantId);
            participant.IsAttending = isAttending;
            _participantRepository.Update(participant);
        }
        public void MarkAsPaid(int participantId, int eventId, decimal amount)
        {
            var participant = _participantRepository.GetById(participantId);
            if (participant == null)
                throw new NotFoundException("Participant", participantId);
            participant.HasPaid = true;
            participant.AmountContributed = amount;
            _participantRepository.Update(participant);
        }
        public IEnumerable<Participant> GetParticipantsByEvent(int eventId)
        {
            var eventData = _eventRepository.GetById(eventId);

            if (eventData == null || eventData.ParticipantIds == null)
                return new List<Participant>();

            return eventData.ParticipantIds
                .Select(id => _participantRepository.GetById(id))
                .Where(p => p != null)
                .ToList();
        }
        private int GetNextParticipantId()
        {
            var allParticipants = _participantRepository.GetAll();

            if (allParticipants == null || !allParticipants.Any())
                return 1;

            return allParticipants.Max(p => p.Id) + 1;
        }
    }
}
