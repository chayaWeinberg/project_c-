using GatherUp.Core.DO;

namespace GatherUp.BL.Interfaces
{
    public interface IPersonService
    {
        Person? Authenticate(string email, string password);
        void AddPerson(Person person);
        void UpdatePerson(Person person);
        Person? GetByEmail(string email);
        Person? GetById(int id);
        bool IsEventManager(int personId, int eventId);
    }
}
