using Gym.DAL;
using Gym.Entities;
using Microsoft.EntityFrameworkCore; // Cần dòng này để dùng ToListAsync
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks; // Cần dòng này để dùng Task

namespace Gym.BLL
{
    public class ScheduleBLL : BaseBLL
    {
        private readonly GenericRepository<Schedule> _repo;
        public ScheduleBLL() { _repo = new GenericRepository<Schedule>(_context); }

        // --- CÁC HÀM ASYNC (QUAN TRỌNG: DÙNG CHO UI ĐỂ TRÁNH ĐƠ) ---

        // 1. Các hàm cơ bản (CRUD)
        public async Task<List<Schedule>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task AddAsync(Schedule s) => await _repo.AddAsync(s);
        public async Task UpdateAsync(Schedule s) => await _repo.UpdateAsync(s);
        public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);

        // 2. Lọc theo ngày (Async) - Thay thế cho GetByDate cũ
        public async Task<List<Schedule>> GetByDateAsync(DateTime date)
        {
            return await _context.Schedules
                .Where(s => s.TrainingDate.Date == date.Date)
                .OrderBy(s => s.Shift)
                .ToListAsync(); // Dùng ToListAsync thay vì ToList
        }

        // 3. Tìm kiếm (Async) - Thay thế cho Search cũ
        public async Task<List<Schedule>> SearchAsync(string keyword)
        {
            return await _context.Schedules
               .Where(s => s.MemberName.Contains(keyword) || s.PTName.Contains(keyword))
               .ToListAsync();
        }

        // --- GIỮ LẠI CÁC HÀM ĐỒNG BỘ CŨ (NẾU CẦN TƯƠNG THÍCH) ---
        public List<Schedule> GetAll() => _repo.GetAllAsync().Result;
        public List<Schedule> GetByDate(DateTime date) => GetByDateAsync(date).Result;
    }
}