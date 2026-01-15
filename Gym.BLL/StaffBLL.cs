using Gym.DAL;
using Gym.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks; // Cần dòng này

namespace Gym.BLL
{
    public class StaffBLL : BaseBLL
    {
        private readonly GenericRepository<Staff> _repo;
        public StaffBLL() { _repo = new GenericRepository<Staff>(_context); }

        // --- CÁC HÀM CŨ (GIỮ NGUYÊN HOẶC XÓA NẾU KHÔNG DÙNG) ---
        public List<Staff> GetAll() => _repo.GetAllAsync().Result;

        // --- BỔ SUNG CÁC HÀM ASYNC (ĐỂ SỬA LỖI ĐƠ MÁY) ---
        public async Task<List<Staff>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task AddAsync(Staff s) => await _repo.AddAsync(s);
        public async Task UpdateAsync(Staff s) => await _repo.UpdateAsync(s);
        public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);

        public List<Staff> Search(string keyword)
        {
            return _context.Staffs
                .Where(s => s.FullName.Contains(keyword) || s.Phone.Contains(keyword))
                .ToList();
        }
    }
}