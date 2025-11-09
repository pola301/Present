using Present.BLL.Services.Abstraction;
using Present.DAL.Entities;
using Present.DAL.Repos.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Present.BLL.Services.Implementation
{
    public class KashafService : IKashafService
    {
        private readonly IKashafRepo _repo;

        public KashafService(IKashafRepo repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Kashaf>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Kashaf?> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Kashaf?> AddAsync(Kashaf kashaf)
        {
            if (kashaf == null)
                return null;

            return await _repo.AddAsync(kashaf);
        }

        public async Task<Kashaf?> UpdateAsync(Kashaf kashaf)
        {
            if (kashaf == null)
                return null;

            return await _repo.UpdateAsync(kashaf);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var deleted = await _repo.DeleteAsync(id);
            return deleted != null;
        }
    }
}
