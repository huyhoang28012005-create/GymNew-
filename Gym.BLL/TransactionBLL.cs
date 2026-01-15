using Gym.DAL;
using Gym.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks; // Cần thiết cho Async

namespace Gym.BLL
{
    public class TransactionBLL : BaseBLL
    {
        private readonly GenericRepository<Transaction> _repo;

        public TransactionBLL()
        {
            _repo = new GenericRepository<Transaction>(_context);
        }

        // --- 1. HÀM ASYNC ĐỂ SỬA LỖI ---
        public async Task<List<Transaction>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        // --- 2. HÀM ĐĂNG KÝ GÓI (XỬ LÝ GIAO DỊCH PHỨC TẠP) ---
        // Hàm này thực hiện 2 việc cùng lúc: Lưu hóa đơn & Cập nhật hạn dùng cho Hội viên
        public bool RegisterPackage(Transaction trans, string memberId, int durationDays)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    // Bước 1: Thêm hóa đơn vào bảng Transaction
                    _context.Transactions.Add(trans);

                    // Bước 2: Cập nhật thông tin Hội viên (Ngày hết hạn, Gói tập)
                    var member = _context.Members.Find(memberId);
                    if (member != null)
                    {
                        member.Package = trans.PackageName;

                        // Logic ngày bắt đầu: 
                        // Nếu còn hạn thì cộng nối tiếp, nếu hết hạn thì tính từ hôm nay
                        if (member.EndDate > DateTime.Now)
                        {
                            member.EndDate = member.EndDate.AddDays(durationDays);
                        }
                        else
                        {
                            member.StartDate = DateTime.Now;
                            member.EndDate = DateTime.Now.AddDays(durationDays);
                        }

                        member.IsActive = true;
                    }

                    // Bước 3: Lưu tất cả thay đổi xuống DB
                    _context.SaveChanges();

                    // Xác nhận giao dịch thành công
                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    // Có lỗi thì hoàn tác tất cả
                    transaction.Rollback();
                    return false;
                }
            }
        }
    }
}