using System;
using System.Collections.Generic;
using GatherUp.Core.DO;

namespace GatherUp.Infrastructure.Data
{
    public static class SeedData
    {
        public static List<EventManager> Managers =>
            new List<EventManager>
            {
                new() { Id = 1, Name = "שימי כהן", Email = "dana@example.com" }
            };

        public static List<EventHost> Hosts =>
            new List<EventHost>
            {
                new() { Id = 1, Name = "יוסי לוי", Email = "yosi@example.com" }
            };

        public static List<Participant> Participants =>
            new List<Participant>
            {
                new() { Id = 1, Name = "שלמה גולן", Email = "michal@example.com", IsAttending = true, ContactPreferences = ContactPreference.Email },
                new() { Id = 2, Name = "אהרון שפירא", Email = "ron@example.com", IsAttending = null, ContactPreferences = ContactPreference.WhatsApp }
            };

        public static List<Poll> Polls =>
            new List<Poll>
            {
                new()
                {
                    Id = 1,
                    Name = "פרטים התחלתיים",
                    Description = new Description("תאריך ומיקום האירוע"),
                    Questions = new List<PollQuestion>
                    {
                        new() { Id = 1, QuestionText = "איזה תאריך מתאים?", Options = new List<string> { "15/08", "22/08", "29/08" } },
                        new() { Id = 2, QuestionText = "איפה לקיים?", Options = new List<string> { "תל אביב", "ירושלים", "חיפה" } }
                    }
                },
                new()
                {
                    Id = 2,
                    Name = "העד אוכל",
                    Description = new Description("סקר המשך"),
                    Questions = new List<PollQuestion>
                    {
                        new() { Id = 3, QuestionText = "העדפת תפריט?", Options = new List<string> { "בשרי", "צמחוני", "טבעוני" } }
                    }
                }
            };

        public static List<VendorAllocation> Vendors =>
            new List<VendorAllocation>
            {
                new() { Id = 1, Name = "קייטרינג אלפא", AmountOwed = 3500m, HasReceipt = false }
            };

        public static List<GatherEvent> Events =>
            new List<GatherEvent>
            {
                new()
                {
                    Id = 1,
                    Name = "מסיבת סיום תשפו",
                    Date = new DateTime(2025, 8, 22),
                    Location = "בני ברק",
                    ManagerId = 1,
                    HostId = 1,
                    ParticipantIds = new List<int> { 1, 2 },
                    Vendors = new List<VendorAllocation>(Vendors),
                    PollIds = new List<int> { 1, 2 }
                }
            };
    }
}