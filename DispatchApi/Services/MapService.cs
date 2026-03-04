using DispatchApi.Data;
using DispatchApi.Models;
using Microsoft.EntityFrameworkCore;
namespace DispatchApi.Services
{
    public class MapService
    {
        private readonly AppDbContext _context;

        public MapService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> UploadNetworkCsvAsync(IFormFile file)
        {
            // 1. Clear the old map data (optional, but good for testing new maps)
            var oldEdges = await _context.RoadEdges.ToListAsync();
            _context.RoadEdges.RemoveRange(oldEdges);
            await _context.SaveChangesAsync();

            int count = 0;

            // 2. Read the uploaded CSV file
            using var stream = new StreamReader(file.OpenReadStream());
            string headerLine = await stream.ReadLineAsync();

            string line;
            while ((line = await stream.ReadLineAsync()) != null)
            {
                var values = line.Split(',');

                if (values.Length >= 3 && int.TryParse(values[2], out int cost))
                {
                    var edge = new RoadEdge
                    {
                        Source = values[0].Trim(),
                        Target = values[1].Trim(),
                        Cost = cost
                    };
                    _context.RoadEdges.Add(edge);
                    count++;
                }
            }

            await _context.SaveChangesAsync();
            return count; 
        }
    }
}