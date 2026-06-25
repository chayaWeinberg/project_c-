using GatherUp.Core.DO;
using System.Collections.Generic;

namespace GatherUp.BL.Interfaces
{
    public interface IPollService
    {
        Poll GetPollById(int id);
        IEnumerable<Poll> GetPollsByEvent(int eventId);
        void AddPoll(Poll poll);
        void AddPollToEvent(int eventId, Poll poll);
        void SubmitAnswer(int pollId, int questionId, int participantId, int selectedOptionIndex);
        object GetPollResults(int pollId);
    }
}