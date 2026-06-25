using GatherUp.BL.Interfaces;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;

namespace GatherUp.BL.Services
{
    public class PersonService : IPersonService
    {
        private readonly IRepository<Person> _personRepository;
        private readonly IRepository<Participant> _participantRepository;
        private readonly IRepository<GatherEvent> _eventRepository;

        public PersonService(IRepository<Person> personRepository, IRepository<Participant> participantRepository, IRepository<GatherEvent> eventRepository)
        {
            _personRepository = personRepository;
            _participantRepository = participantRepository;
            _eventRepository = eventRepository;
        }

        public Person? Authenticate(string email, string password)
        {
            var person = GetByEmail(email);
            if (person != null && person.Password == password)
                return person;
            return null;
        }

        public void AddPerson(Person person)
        {
            var existing = GetByEmail(person.Email);
            if (existing != null)
                throw new InvalidOperationException("Email already exists");

            if (person.Id == 0)
            {
                var all = _personRepository.GetAll();
                person.Id = all.Any() ? all.Max(p => p.Id) + 1 : 1;
            }
            _personRepository.Add(person);
        }

        public void UpdatePerson(Person person)
        {
            _personRepository.Update(person);
        }

        public Person? GetByEmail(string email)
        {
            var fromPersons = _personRepository.GetAll()
                .FirstOrDefault(p => p.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            if (fromPersons != null) return fromPersons;

            return _participantRepository.GetAll()
                .FirstOrDefault(p => p.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public Person? GetById(int id)
        {
            return _personRepository.GetById(id);
        }

        public bool IsEventManager(int personId, int eventId)
        {
            var evt = _eventRepository.GetById(eventId);
            return evt?.ManagerId == personId;
        }
    }
}
