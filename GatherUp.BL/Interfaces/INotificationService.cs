using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.BL.Interfaces
{
    public interface INotificationService
    {
        void SendEventUpdatedNotification(int eventId);
        void SendNewPollNotification(int eventId);
        void SendReminderToParticipants(int eventId);
        void SendInvitationsToAll(int eventId);
        void NotifyManagerAttendanceConfirmed(int eventId, string participantName);
        void NotifyManagerPaymentReceived(int eventId, string participantName, decimal amount);
    }
}
