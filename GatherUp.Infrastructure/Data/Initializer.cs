

using System;
using System.Collections.Generic;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;

namespace GatherUp.Infrastructure.Data
{
    public static class Initializer
    {
        public static void Seed(IRepository<Participant> participants,
                                IRepository<Poll> polls,
                                IRepository<GatherEvent> eventRepo)
        {
            if (participants == null) throw new ArgumentNullException(nameof(participants));
            if (polls == null) throw new ArgumentNullException(nameof(polls));
            if (eventRepo == null) throw new ArgumentNullException(nameof(eventRepo));

            SeedParticipants(participants);
            SeedPolls(polls);
            SeedEvents(eventRepo);
        }

        public static void SeedParticipants(IRepository<Participant> participants)
        {
            if (participants == null) throw new ArgumentNullException(nameof(participants));
            var items = SeedData.Participants ?? new List<Participant>();
            foreach (var p in items)
                participants.Add(p);
        }

        public static void SeedPolls(IRepository<Poll> polls)
        {
            if (polls == null) throw new ArgumentNullException(nameof(polls));
            var items = SeedData.Polls ?? new List<Poll>();
            foreach (var p in items)
                polls.Add(p);
        }

        public static void SeedEvents(IRepository<GatherEvent> eventRepo)
        {
            if (eventRepo == null) throw new ArgumentNullException(nameof(eventRepo));
            var items = SeedData.Events ?? new List<GatherEvent>();
            foreach (var e in items)
                eventRepo.Add(e);
        }
    }
}