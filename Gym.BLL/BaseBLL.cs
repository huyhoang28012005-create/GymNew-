using Gym.DAL;
using System;

namespace Gym.BLL
{
    public class BaseBLL : IDisposable
    {
        protected readonly GymDbContext _context;

        public BaseBLL()
        {
            _context = new GymDbContext();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}