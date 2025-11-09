using Present.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Present.DAL.Repos.Abstraction
{
    public interface IKashafRepo
    {
        public Task<IEnumerable<Kashaf>> GetAllAsync();
        public Task<Kashaf?> GetByIdAsync(int id);
        Task<Kashaf?> AddAsync(Kashaf kashaf);
        Task<Kashaf?> UpdateAsync(Kashaf kashaf);
        Task<Kashaf?> DeleteAsync(int id);
    }
}
