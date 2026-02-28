using Application.DTOs;
using Application.Interfaces;
using Application.Wrapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.External
{
    public class HotelBedsService : IHotelService
    {
        private readonly HttpClient _httpClient;
        private readonly IHotelBookingRepository _bookingRepository;
        private readonly IAuditLogRepository _auditRepo;

        public HotelBedsService(HttpClient httpClient, IHotelBookingRepository bookingRepository, IAuditLogRepository auditRepo)
        {
            _httpClient = httpClient;
            _bookingRepository = bookingRepository;
            _auditRepo = auditRepo;
        }

        public async Task<ApiResponse<string>> SearchAsync(string city, DateTime checkIn, DateTime checkOut, int guests)
        {
            var requestBody = new
            {
                destination = city,
                checkIn = checkIn.ToString("yyyy-MM-dd"),
                checkOut = checkOut.ToString("yyyy-MM-dd"),
                occupancy = new[]
                {
                new { rooms = 1, adults = guests }
            }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync("availability", content);

            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return ApiResponse<string>.FailureResult(
                    $"External API failed: {response.ReasonPhrase}",
                    (int)response.StatusCode);
            }

            return ApiResponse<string>.SuccessResult(
                responseContent,
                "Hotels fetched successfully",
                200);
        }

        public async Task<ApiResponse<string>> BookAsync(int agentId, HotelBookingRequest request)
        {
            HotelBooking? booking = null;

            try
            {
                // 1️⃣ Create Pending Booking
                booking = new HotelBooking(
                    agentId,
                    request.HotelId,
                    request.HotelName,
                    request.City,
                    request.CheckIn,
                    request.CheckOut,
                    request.Guests);

                await _bookingRepository.AddAsync(booking);
                await _bookingRepository.SaveChangesAsync();

                // 🔎 Audit: Booking Created
                await _auditRepo.AddAsync(
                    new AuditLog(agentId, "BOOKING_CREATED", "Pending booking created"));
                await _auditRepo.SaveChangesAsync();

                // 2️⃣ Simulate External API Call
                await Task.Delay(500);

                var fakeApiResponse = """
                                {
                                    "confirmationNumber": "CONF123456",
                                    "status": "CONFIRMED"
                                }
                                """;

                // 3️⃣ Confirm Booking
                booking.Confirm(500, fakeApiResponse);
                await _bookingRepository.SaveChangesAsync();

                // 🔎 Audit: Booking Confirmed
                await _auditRepo.AddAsync(
                    new AuditLog(agentId, "BOOKING_CONFIRMED", "Booking confirmed successfully"));
                await _auditRepo.SaveChangesAsync();

                return ApiResponse<string>.SuccessResult(
                    fakeApiResponse,
                    "Booking confirmed",
                    200);
            }
            catch (Exception ex)
            {
                if (booking != null)
                {
                    booking.Fail(ex.Message);
                    await _bookingRepository.SaveChangesAsync();
                }

                await _auditRepo.AddAsync(
                    new AuditLog(agentId, "BOOKING_FAILED", ex.Message));
                await _auditRepo.SaveChangesAsync();

                return ApiResponse<string>.FailureResult(
                    "Booking failed",
                    400);
            }
        }
    }
}
