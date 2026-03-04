using DispatchApi.Data;
using DispatchApi.Models;

namespace DispatchApi.Services
{
    public class CallService
    {
        private readonly AppDbContext _context;

        public CallService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> RecordCallerAsync(CreateCallerRequest request)
        {
            var caller = new CallerRecord
            {
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                Sex = request.Sex,
                CallersRem = request.CallersRem,
                CallersDate = DateTime.UtcNow 
            };

            _context.CallerRecords.Add(caller);
            await _context.SaveChangesAsync();

            return caller.Id;
        }

        public async Task<Guid> RecordPhoneDetailsAsync(CreatePhoneRequest request)
        {
            var phoneRecord = new PhoneRecord
            {
                PhoneNumber = request.PhoneNumber,
                PhoneMake = request.PhoneMake,
                PhoneModel = request.PhoneModel,
                PhoneRemark = request.PhoneRemark,
                TimeCalled = DateTime.UtcNow
            };

            _context.PhoneRecords.Add(phoneRecord);
            await _context.SaveChangesAsync();

            return phoneRecord.Id;
        }
    }
}