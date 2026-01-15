using Gym.DAL;
using Gym.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks; // Cần dòng này để dùng Task

namespace Gym.BLL
{
    public class EquipmentBLL : BaseBLL
    {
        private readonly GenericRepository<Equipment> _repo;
        public EquipmentBLL() { _repo = new GenericRepository<Equipment>(_context); }

        // --- CÁC HÀM ĐỒNG BỘ (GIỮ LẠI CHO UI CŨ NẾU CẦN) ---
        public List<Equipment> GetAll() => _repo.GetAllAsync().Result;
        public void Add(Equipment e) => _repo.AddAsync(e).Wait();
        public void Update(Equipment e) => _repo.UpdateAsync(e).Wait();
        public void Delete(string id) => _repo.DeleteAsync(id).Wait();

        // --- BỔ SUNG CÁC HÀM ASYNC (CHO UI MỚI) ---
        public async Task<List<Equipment>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task AddAsync(Equipment e) => await _repo.AddAsync(e);
        public async Task UpdateAsync(Equipment e) => await _repo.UpdateAsync(e);
        public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);

        public List<Equipment> Search(string keyword)
        {
            return _context.Equipments.Where(e => e.EquipName.Contains(keyword)).ToList();
        }
    }
}