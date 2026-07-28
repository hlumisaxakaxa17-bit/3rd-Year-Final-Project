using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using FoodRescue.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Services
{
    public class RequestService : IRequestService
    {
        private readonly FoodRescueContext _context;

        public RequestService(FoodRescueContext context)
        {
            _context = context;
        }

        public async Task<Request> CreateRequest(CreateRequestDto dto)
        {
            var request = new Request
            {
                BeneficiaryId = dto.BeneficiaryId,
                Quantity = dto.Quantity,
                RequestDate = DateTime.Now,
                RequestStatus = "Pending"
            };

            _context.Requests.Add(request);
            await _context.SaveChangesAsync();

            return request;
        }

        public async Task<List<Request>> GetAllRequests()
        {
            return await _context.Requests
                .Include(r => r.Beneficiary)
                .ToListAsync();
        }

        public async Task<Request?> GetRequestById(int id)
        {
            return await _context.Requests
                .Include(r => r.Beneficiary)
                .FirstOrDefaultAsync(r => r.RequestId == id);
        }

        public async Task<List<Request>> GetRequestsByBeneficiary(
            int beneficiaryId)
        {
            return await _context.Requests
                .Where(r => r.BeneficiaryId == beneficiaryId)
                .ToListAsync();
        }

        public async Task<Request?> UpdateRequest(
            int id,
            UpdateRequestDto dto)
        {
            var request = await _context.Requests.FindAsync(id);

            if (request == null)
            {
                return null;
            }

            request.Quantity = dto.Quantity;
            request.RequestStatus = dto.RequestStatus;

            await _context.SaveChangesAsync();

            return request;
        }

        public async Task<bool> DeleteRequest(int id)
        {
            var request = await _context.Requests.FindAsync(id);

            if (request == null)
            {
                return false;
            }

            _context.Requests.Remove(request);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}