using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Glory77.Models;

namespace Glory77.Services
{
    public interface IVoucherSequenceService
    {
        Task<(int number, int sequence)> GetNextVoucherNumberAsync(string voucherType);
        Task<int> GetNextSequenceAsync(string voucherType);
        Task<bool> ReserveVoucherNumberAsync(string voucherType, int number, int sequence);
        Task CommitSequenceAsync(string voucherType, int sequence);
    }

    public class VoucherSequenceService : IVoucherSequenceService
    {
        private readonly ApplicationDbContext _context;

        public VoucherSequenceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(int number, int sequence)> GetNextVoucherNumberAsync(string voucherType)
        {
            if (string.IsNullOrWhiteSpace(voucherType))
                throw new ArgumentException("Voucher type cannot be null or empty", nameof(voucherType));

            var year = DateTime.UtcNow.Year;
            var sequence = await _context.VoucherSequences
                .FirstOrDefaultAsync(vs => vs.VoucherType == voucherType && vs.Year == year);

            if (sequence == null)
            {
                // If sequence doesn't exist, create it with default values
                sequence = new VoucherSequence
                {
                    VoucherType = voucherType,
                    Year = year,
                    LastNumber = 0,
                    LastSequence = 0,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.VoucherSequences.Add(sequence);
                await _context.SaveChangesAsync();
            }

            var nextSequence = sequence.LastSequence + 1;

            // number aligns with sequence for formatted number generation
            return (nextSequence, nextSequence);
        }

        public async Task<int> GetNextSequenceAsync(string voucherType)
        {
            if (string.IsNullOrWhiteSpace(voucherType))
                throw new ArgumentException("Voucher type cannot be null or empty", nameof(voucherType));

            var year = DateTime.Now.Year;
            var sequence = await _context.VoucherSequences
                .FirstOrDefaultAsync(vs => vs.VoucherType == voucherType && vs.Year == year);

            if (sequence == null)
            {
                sequence = new VoucherSequence
                {
                    VoucherType = voucherType,
                    Year = year,
                    LastSequence = 0,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.VoucherSequences.Add(sequence);
                await _context.SaveChangesAsync();
            }

            return sequence.LastSequence + 1;
        }

        public async Task<bool> ReserveVoucherNumberAsync(string voucherType, int number, int sequence)
        {
            if (string.IsNullOrWhiteSpace(voucherType))
                throw new ArgumentException("Voucher type cannot be null or empty", nameof(voucherType));

            var year = DateTime.UtcNow.Year;
            var sequenceRecord = await _context.VoucherSequences
                .FirstOrDefaultAsync(vs => vs.VoucherType == voucherType && vs.Year == year);

            if (sequenceRecord == null)
                return false;

            // Update the sequence to the new values if they are higher
            if (sequence > sequenceRecord.LastSequence)
            {
                sequenceRecord.LastNumber = sequence;
                sequenceRecord.LastSequence = sequence;
                sequenceRecord.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
            }

            return true;
        }
        
        public async Task CommitSequenceAsync(string voucherType, int sequence)
        {
            if (string.IsNullOrWhiteSpace(voucherType))
                throw new ArgumentException("Voucher type cannot be null or empty", nameof(voucherType));

            var year = DateTime.Now.Year;
            var row = await _context.VoucherSequences
                .FirstAsync(vs => vs.VoucherType == voucherType && vs.Year == year);
            
            if (sequence > row.LastSequence)
            {
                row.LastSequence = sequence;
                row.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        private int GetStartNumberByType(string type)
        {
            return type switch
            {
                "CREDIT_RECHARGE" => 0,
                "CASH_RECHARGE" => 0,
                "BANK_DEPOSIT" => 0,
                "FINANCIAL_TRANSFER" => 0,
                _ => 1
            };
        }
    }
}
