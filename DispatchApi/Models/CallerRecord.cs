using DispatchApi.Models;

namespace DispatchApi.Models
{
    public class CallerRecord : BaseEntity
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Sex { get; set; }
        public DateTime CallersDate { get; set; }
        public string CallersRem { get; set; }
    }
}