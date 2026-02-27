using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IHotelService
    {
        Task<string> SearchAsync(string city, DateTime checkIn, DateTime checkOut, int guests);
    }
}
