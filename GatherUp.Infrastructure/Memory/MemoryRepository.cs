using GatherUp.Core.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.Infrastructure.Memory
{
    public class MemoryRepository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly List<T> _data = new();

        public void Add(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            if (entity.Id <= 0)
            {
                entity.Id = _data.Any() ? _data.Max(e => e.Id) + 1 : 1;
            }

            _data.Add(entity);
        }

        public T? GetById(int id) => _data.FirstOrDefault(e => e.Id == id);
        public IEnumerable<T> GetAll() => _data;

        public void Update(T entity)
        {
            var index = _data.FindIndex(e => e.Id == entity.Id);
            if (index >= 0) _data[index] = entity;
        }

        public void Delete(int id) => _data.RemoveAll(e => e.Id == id);
    }
}
