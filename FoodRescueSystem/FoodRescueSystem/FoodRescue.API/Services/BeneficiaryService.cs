using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using FoodRescue.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodRescue.API.Services
{
    public class BeneficiaryService : IBeneficiaryService
    {
        private readonly FoodRescueContext _context;

        public BeneficiaryService(FoodRescueContext context)
        {
            _context = context;
        }

        public async Task<BeneficiaryResponseDto> CreateBeneficiary(
            CreateBeneficiaryDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == dto.UserId);

            if (user == null)
            {
                throw new ArgumentException(
                    "The selected user does not exist.");
            }

            var existingBeneficiary = await _context.Beneficiaries
                .AnyAsync(b => b.UserId == dto.UserId);

            if (existingBeneficiary)
            {
                throw new ArgumentException(
                    "This user is already registered as a beneficiary.");
            }

            var beneficiary = new Beneficiary
            {
                UserId = dto.UserId,
                IncomeLevel = dto.IncomeLevel,
                Location = dto.Location,
                VerificationStatus = "Pending"
            };

            _context.Beneficiaries.Add(beneficiary);
            await _context.SaveChangesAsync();

            return MapToDto(beneficiary, user);
        }

        public async Task<List<BeneficiaryResponseDto>>
            GetAllBeneficiaries()
        {
            return await _context.Beneficiaries
                .AsNoTracking()
                .Include(b => b.User)
                .Select(b => new BeneficiaryResponseDto
                {
                    BeneficiaryId = b.BeneficiaryId,
                    UserId = b.UserId,
                    FirstName = b.User != null
                        ? b.User.FirstName
                        : null,
                    LastName = b.User != null
                        ? b.User.LastName
                        : null,
                    Email = b.User != null
                        ? b.User.Email
                        : null,
                    IncomeLevel = b.IncomeLevel,
                    Location = b.Location,
                    VerificationStatus = b.VerificationStatus
                })
                .ToListAsync();
        }

        public async Task<BeneficiaryResponseDto?>
            GetBeneficiaryById(int id)
        {
            return await _context.Beneficiaries
                .AsNoTracking()
                .Where(b => b.BeneficiaryId == id)
                .Select(b => new BeneficiaryResponseDto
                {
                    BeneficiaryId = b.BeneficiaryId,
                    UserId = b.UserId,
                    FirstName = b.User != null
                        ? b.User.FirstName
                        : null,
                    LastName = b.User != null
                        ? b.User.LastName
                        : null,
                    Email = b.User != null
                        ? b.User.Email
                        : null,
                    IncomeLevel = b.IncomeLevel,
                    Location = b.Location,
                    VerificationStatus = b.VerificationStatus
                })
                .FirstOrDefaultAsync();
        }

        public async Task<BeneficiaryResponseDto?>
            GetBeneficiaryByUserId(int userId)
        {
            return await _context.Beneficiaries
                .AsNoTracking()
                .Where(b => b.UserId == userId)
                .Select(b => new BeneficiaryResponseDto
                {
                    BeneficiaryId = b.BeneficiaryId,
                    UserId = b.UserId,
                    FirstName = b.User != null
                        ? b.User.FirstName
                        : null,
                    LastName = b.User != null
                        ? b.User.LastName
                        : null,
                    Email = b.User != null
                        ? b.User.Email
                        : null,
                    IncomeLevel = b.IncomeLevel,
                    Location = b.Location,
                    VerificationStatus = b.VerificationStatus
                })
                .FirstOrDefaultAsync();
        }

        public async Task<BeneficiaryResponseDto?> UpdateBeneficiary(
            int id,
            UpdateBeneficiaryDto dto)
        {
            var beneficiary = await _context.Beneficiaries
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.BeneficiaryId == id);

            if (beneficiary == null)
            {
                return null;
            }

            beneficiary.IncomeLevel = dto.IncomeLevel;
            beneficiary.Location = dto.Location;

            await _context.SaveChangesAsync();

            return MapToDto(beneficiary, beneficiary.User);
        }

        public async Task<bool> DeleteBeneficiary(int id)
        {
            var beneficiary = await _context.Beneficiaries
                .Include(b => b.Requests)
                .FirstOrDefaultAsync(
                    b => b.BeneficiaryId == id);

            if (beneficiary == null)
            {
                return false;
            }

            if (beneficiary.Requests.Any())
            {
                throw new InvalidOperationException(
                    "This beneficiary cannot be deleted because requests are linked to them.");
            }

            _context.Beneficiaries.Remove(beneficiary);
            await _context.SaveChangesAsync();

            return true;
        }

        private static BeneficiaryResponseDto MapToDto(
            Beneficiary beneficiary,
            User? user)
        {
            return new BeneficiaryResponseDto
            {
                BeneficiaryId = beneficiary.BeneficiaryId,
                UserId = beneficiary.UserId,
                FirstName = user?.FirstName,
                LastName = user?.LastName,
                Email = user?.Email,
                IncomeLevel = beneficiary.IncomeLevel,
                Location = beneficiary.Location,
                VerificationStatus =
                    beneficiary.VerificationStatus
            };
        }
    }
}