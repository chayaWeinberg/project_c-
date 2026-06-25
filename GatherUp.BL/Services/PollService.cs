using GatherUp.BL.Interfaces;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;
using GatherUp.Core.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace GatherUp.BL.Services
{
    public class PollService: IPollService
    {
        private readonly IRepository<Poll> _pollRepository;
        private readonly IRepository<Participant> _participantRepository;
        private readonly IRepository<GatherEvent> _eventRepository;

        public PollService(
            IRepository<Poll> pollRepository,
            IRepository<Participant> participantRepository,
            IRepository<GatherEvent> eventRepository)
        {
            _pollRepository = pollRepository;
            _participantRepository = participantRepository;
            _eventRepository = eventRepository;
        }
        public Poll GetPollById(int id)
        {
            var poll = _pollRepository.GetById(id);
            if (poll == null)
                throw new NotFoundException("Poll", id);
            return poll;
        }
        public void AddPoll(Poll poll)
        {
            if (poll.Id == 0)
            {
                var all = _pollRepository.GetAll();
                poll.Id = all.Any() ? all.Max(p => p.Id) + 1 : 1;
            }
            _pollRepository.Add(poll);
        }

        public void AddPollToEvent(int eventId, Poll poll)
        {
            var evt = _eventRepository.GetById(eventId);
            if (evt == null)
                throw new NotFoundException("Event", eventId);

            if (poll.Id == 0)
            {
                var all = _pollRepository.GetAll();
                poll.Id = all.Any() ? all.Max(p => p.Id) + 1 : 1;
            }
            _pollRepository.Add(poll);
            evt.PollIds.Add(poll.Id);
            _eventRepository.Update(evt);
        }
        public IEnumerable<Poll> GetPollsByEvent(int eventId)
        {
            var evt = _eventRepository.GetById(eventId);
            if (evt == null)
                throw new NotFoundException("Event", eventId);

            return _pollRepository.GetAll()
                .Where(p => evt.PollIds.Contains(p.Id))
                .ToList();
        }
        public void SubmitAnswer(int pollId, int questionId, int participantId, int selectedOptionIndex)
        {
            var poll = _pollRepository.GetById(pollId);
            if (poll == null)
                throw new NotFoundException("Poll", pollId);
            var question = poll.Questions.FirstOrDefault(q => q.Id == questionId);

            if (question == null)
                throw new NotFoundException("Question", questionId);

            var existingAnswer = question.ParticipantAnswers
                .FirstOrDefault(a => a.ParticipantId == participantId);

            if (existingAnswer != null)
            {
                existingAnswer.SelectedOptionIndex = selectedOptionIndex;
            }
            else
            {
                question.ParticipantAnswers.Add(new ParticipantAnswer
                {
                    ParticipantId = participantId,
                    SelectedOptionIndex = selectedOptionIndex
                });
            }

            _pollRepository.Update(poll);
        }
        public object GetPollResults(int pollId)
        {
            var poll = _pollRepository.GetById(pollId);
            if (poll == null)
                return new { };

            return poll.Questions
                .Select(q => new
                {
                    QuestionText = q.QuestionText,
                    Results = q.Options
                        .Select((option, index) => new
                        {
                            Option = option,
                            Count = q.ParticipantAnswers.Count(a => a.SelectedOptionIndex == index)
                        })
                });
        }



    }
}
