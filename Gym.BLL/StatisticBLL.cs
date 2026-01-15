using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gym.BLL
{
    // Tạo class DTO nhỏ ngay đây để hứng dữ liệu (hoặc tách file riêng)
    public class RevenueReportDTO
    {
        public DateTime Date { get; set; }
        public string Content { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Note { get; set; } = string.Empty;
    }

    public class StatisticBLL : BaseBLL
    {
        // 1. Lấy báo cáo doanh thu
        public async Task<List<RevenueReportDTO>> GetRevenueReportAsync(DateTime from, DateTime to)
        {
            return await _context.Transactions
                .Where(t => t.RegisterDate >= from && t.RegisterDate <= to)
                .OrderByDescending(t => t.RegisterDate)
                .Select(t => new RevenueReportDTO
                {
                    Date = t.RegisterDate,
                    Content = t.MemberName + " (" + t.PackageName + ")",
                    Amount = t.FinalPrice,
                    Note = t.StaffName
                })
                .ToListAsync();
        }

        // 2. Lấy khách mới
        public async Task<List<Member>> GetNewMembersReportAsync(DateTime from, DateTime to)
        {
            return await _context.Members
                .Where(m => m.StartDate >= from && m.StartDate <= to)
                .ToListAsync();
        }

        // 3. Lấy khách sắp hết hạn
        public async Task<List<Member>> GetExpiringMembersReportAsync(int days)
        {
            DateTime future = DateTime.Now.AddDays(days);
            return await _context.Members
                .Where(m => m.EndDate >= DateTime.Now && m.EndDate <= future)
                .ToListAsync();
        }

        // 4. Lấy khách đang tập hôm nay
        public async Task<object> GetTrainingMembersReportAsync()
        {
            // Trả về danh sách nặc danh (Anonymous Type)
            var list = await _context.Schedules
               .Where(s => s.TrainingDate.Date == DateTime.Today)
               .Select(s => new {
                   Member = s.MemberName,
                   PT = s.PTName,
                   Ca = s.Shift,
                   BaiTap = s.Content
               }).ToListAsync();
            return list;
        }

        // --- DASHBOARD COUNTERS ---
        public async Task<decimal> GetTotalRevenueAsync(DateTime from, DateTime to)
        {
            return await _context.Transactions
                .Where(t => t.RegisterDate >= from && t.RegisterDate <= to)
                .SumAsync(t => (decimal?)t.FinalPrice) ?? 0;
        }

        public async Task<int> CountNewMembersAsync(DateTime from, DateTime to) =>
            await _context.Members.CountAsync(m => m.StartDate >= from && m.StartDate <= to);

        public async Task<int> CountTrainingMembersAsync() =>
            await _context.Schedules.CountAsync(s => s.TrainingDate.Date == DateTime.Today);

        public async Task<int> CountExpiringMembersAsync(int days) =>
            await _context.Members.CountAsync(m => m.EndDate >= DateTime.Now && m.EndDate <= DateTime.Now.AddDays(days));
    }
}