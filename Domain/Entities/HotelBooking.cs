using Domain.Enums;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class HotelBooking : BaseEntity
    {
        public int AgentId { get; private set; }
        public string HotelId { get; private set; }
        public string HotelName { get; private set; }
        public string City { get; private set; }
        public DateTime CheckIn { get; private set; }
        public DateTime CheckOut { get; private set; }
        public int Guests { get; private set; }
        public decimal TotalPrice { get; private set; }
        public BookingStatus BookingStatus { get; private set; }
        public string? ApiResponse { get; private set; }
        public DateTime CreatedOn { get; private set; }

        private HotelBooking() { } // EF

        public HotelBooking(
            int agentId,
            string hotelId,
            string hotelName,
            string city,
            DateTime checkIn,
            DateTime checkOut,
            int guests)
        {
            if (agentId <= 0)
                throw new DomainException("Invalid Agent.");

            if (string.IsNullOrWhiteSpace(hotelId))
                throw new DomainException("HotelId is required.");

            if (string.IsNullOrWhiteSpace(hotelName))
                throw new DomainException("Hotel name is required.");

            if (string.IsNullOrWhiteSpace(city))
                throw new DomainException("City is required.");

            if (checkOut <= checkIn)
                throw new DomainException("Check-out must be after check-in.");

            if (guests <= 0)
                throw new DomainException("Guests must be at least 1.");

            AgentId = agentId;
            HotelId = hotelId.Trim();
            HotelName = hotelName.Trim();
            City = city.Trim();
            CheckIn = checkIn;
            CheckOut = checkOut;
            Guests = guests;
            BookingStatus = BookingStatus.Pending;
            CreatedOn = DateTime.UtcNow;
        }

        public void Confirm(decimal totalPrice, string apiResponse)
        {
            if (totalPrice <= 0)
                throw new DomainException("Invalid total price.");

            TotalPrice = totalPrice;
            ApiResponse = apiResponse;
            BookingStatus = BookingStatus.Confirmed;
        }

        public void Fail(string apiResponse)
        {
            ApiResponse = apiResponse;
            BookingStatus = BookingStatus.Failed;
        }
    }
}
