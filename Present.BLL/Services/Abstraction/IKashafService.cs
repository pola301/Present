using Present.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Present.BLL.Services.Abstraction
{
    public interface IKashafService
    {
        Task<IEnumerable<Kashaf>> GetAllAsync();
        Task<Kashaf?> GetByIdAsync(int id);
        Task<Kashaf?> AddAsync(Kashaf kashaf);
        Task<Kashaf?> UpdateAsync(Kashaf kashaf);
        Task<bool> DeleteAsync(int id);
    }
}
