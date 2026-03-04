namespace DispatchApi.Models
{
    public class RouteResult
    {
        public List<string> Path { get; set; }
        public int TotalCost { get; set; }
        public bool IsSuccessful { get; set; }
    }
}
