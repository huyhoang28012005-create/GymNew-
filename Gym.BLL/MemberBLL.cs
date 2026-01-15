using Gym.DAL;
using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gym.BLL
{
    public class MemberBLL : BaseBLL
    {
        private readonly GenericRepository<Member> _repo;

        public MemberBLL()
        {
            _repo = new GenericRepository<Member>(_context);
        }

        public async Task<List<Member>> GetAllAsync() => await _repo.GetAllAsync();

        // Cần hàm đồng bộ cho Form Load ban đầu (để khớp với code UI cũ của bạn)
        public List<Member> GetAll() => _repo.GetAllAsync().Result;

        public async Task AddAsync(Member m) => await _repo.AddAsync(m);
        public async Task UpdateAsync(Member m) => await _repo.UpdateAsync(m);
        public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);

        // Hàm tìm kiếm riêng (Search)
        public List<Member> Search(string keyword)
        {
            return _context.Members
                .Where(m => m.FullName.Contains(keyword) || m.Phone.Contains(keyword) || m.MemberID.Contains(keyword))
                .ToList();
        }

        // Hỗ trợ hàm Add đồng bộ cho UI cũ
        public void Add(Member m) => AddAsync(m).Wait();
        public void Update(Member m) => UpdateAsync(m).Wait();
        public void Delete(string id) => DeleteAsync(id).Wait();
    }
}