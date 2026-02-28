using Application.DTOs;
using Application.Wrapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IHotelService
    {
        Task<ApiResponse<string>> SearchAsync(string city, DateTime checkIn, DateTime checkOut, int guests);
        Task<ApiResponse<string>> BookAsync(int agentId, HotelBookingRequest request);
    }
}
