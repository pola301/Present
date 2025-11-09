using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Present.DAL.Database;
using Present.DAL.Entities;
using Present.DAL.Repos.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Present.DAL.Repos.Implementation
{
    public class KashafRepo : IKashafRepo
    {
        private readonly ApplicationDbContext _db;
        public KashafRepo(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<Kashaf?> AddAsync(Kashaf kashaf)
        {
            if (kashaf != null)
            {
                await _db.Kashaf.AddAsync(kashaf);
                await _db.SaveChangesAsync();
                return kashaf;
            }
            else
            {
                Console.WriteLine("you entered Wrong value");
                return null;
            }
        }

        public async Task<Kashaf?> DeleteAsync(int id)
        {
            var found = await _db.Kashaf.FirstOrDefaultAsync(k => k.Id == id);
            if (found != null)
            {
                _db.Kashaf.Remove(found);
                await _db.SaveChangesAsync();
            }
            return null;
        }

        public async Task<IEnumerable<Kashaf>> GetAllAsync()
        {
            return await _db.Kashaf.ToListAsync();
        }

        public async Task<Kashaf?> GetByIdAsync(int id)
        {
            var found = await _db.Kashaf.FirstOrDefaultAsync(k => k.Id == id);
            if (found != null)
            {
                return found;
            }
            return null;
        }

        public async Task<Kashaf?> UpdateAsync(Kashaf kashaf)
        {
            var found = await _db.Kashaf.FirstOrDefaultAsync(k => k.Id == kashaf.Id);
            if (found != null)
            {
                _db.Kashaf.Update(kashaf);
                await _db.SaveChangesAsync();
                return kashaf;
            }
            return null;
        }
    }
}
