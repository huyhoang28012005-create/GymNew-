using Gym.DAL;
using Gym.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks; // Cần dòng này

namespace Gym.BLL
{
    public class GymPackageBLL : BaseBLL
    {
        private readonly GenericRepository<GymPackage> _repo;
        public GymPackageBLL() { _repo = new GenericRepository<GymPackage>(_context); }

        // --- HÀM ASYNC (MỚI) ---
        public async Task<List<GymPackage>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task AddAsync(GymPackage p) => await _repo.AddAsync(p);
        public async Task UpdateAsync(GymPackage p) => await _repo.UpdateAsync(p);
        public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);

        // --- HÀM ĐỒNG BỘ CŨ (GIỮ LẠI NẾU CẦN) ---
        public List<GymPackage> GetAll() => _repo.GetAllAsync().Result;

        public List<GymPackage> Search(string keyword)
        {
            return _context.Packages.Where(p => p.PackageName.Contains(keyword)).ToList();
        }
    }
}