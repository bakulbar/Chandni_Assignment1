using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistent.Repositories
{
    public class HotelBookingRepository : IHotelBookingRepository
    {
        private readonly AppDbContext _context;

        public HotelBookingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(HotelBooking booking)
            => await _context.HotelBookings.AddAsync(booking);

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
