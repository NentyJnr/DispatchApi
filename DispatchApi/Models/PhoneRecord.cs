using DispatchApi.Models;

namespace DispatchApi.Models
{
    public class PhoneRecord : BaseEntity
    {
        public Guid Id { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneMake { get; set; }
        public string PhoneModel { get; set; }
        public DateTime TimeCalled { get; set; }
        public string PhoneRemark { get; set; }
    }
}
