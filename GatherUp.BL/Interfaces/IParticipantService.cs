using GatherUp.Core.DO;
using System.Collections.Generic;

namespace GatherUp.BL.Interfaces
{
    public interface IParticipantService
    {
        void AddParticipantToEvent(int eventId, Participant participant);
        void UpdateAttendance(int participantId, bool? isAttending);
        void MarkAsPaid(int participantId, int eventId, decimal amount);
        IEnumerable<Participant> GetParticipantsByEvent(int eventId);
    }
}