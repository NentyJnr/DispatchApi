using DispatchApi.Models;

namespace DispatchApi.Models
{
    public class RoadEdge : BaseEntity
    {
        public int Id { get; set; }
        public string Source { get; set; }
        public string Target { get; set; }
        public int Cost { get; set; }
    }
}