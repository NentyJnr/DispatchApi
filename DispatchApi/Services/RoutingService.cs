using DispatchApi.Data;
using DispatchApi.Models;

namespace DispatchApi.Services
{
    public class RoutingService
    {
        private readonly AppDbContext _context;
        public RoutingService(AppDbContext context)
        {
            _context = context;
        }

        public RouteResult CalculateShortestPath(GraphRequest request)
        {
            var dbEdges = _context.RoadEdges.ToList();

            if (!dbEdges.Any())
            {
                return new RouteResult { IsSuccessful = false };
            }

            var networkEdges = dbEdges.Select(e => new Edge
            {
                Source = e.Source,
                Target = e.Target,
                Cost = e.Cost
            }).ToList();

            var distances = new Dictionary<string, int>();
            var previousNodes = new Dictionary<string, string>();
            var unvisitedNodes = new List<string>();

            foreach (var edge in networkEdges)
            {
                if (!unvisitedNodes.Contains(edge.Source)) unvisitedNodes.Add(edge.Source);
                if (!unvisitedNodes.Contains(edge.Target)) unvisitedNodes.Add(edge.Target);
            }

            if (!unvisitedNodes.Contains(request.StartNode) || !unvisitedNodes.Contains(request.DestinationNode))
            {
                return new RouteResult { IsSuccessful = false };
            }

            foreach (var node in unvisitedNodes)
            {
                distances[node] = int.MaxValue;
            }
            distances[request.StartNode] = 0;



            while (unvisitedNodes.Count > 0)
            {
                unvisitedNodes.Sort((x, y) => distances[x].CompareTo(distances[y]));
                var currentNode = unvisitedNodes[0];

                if (currentNode == request.DestinationNode || distances[currentNode] == int.MaxValue)
                    break;

                unvisitedNodes.Remove(currentNode); 

                var neighbors = networkEdges.Where(e => e.Source == currentNode).ToList();

                foreach (var neighbor in neighbors)
                {
                    if (unvisitedNodes.Contains(neighbor.Target))
                    {
                        int tentativeDistance = distances[currentNode] + neighbor.Cost;

                        if (tentativeDistance < distances[neighbor.Target])
                        {
                            distances[neighbor.Target] = tentativeDistance;
                            previousNodes[neighbor.Target] = currentNode;
                        }
                    }
                }
            }

            var path = new List<string>();
            var step = request.DestinationNode;

            if (distances[step] == int.MaxValue)
            {
                return new RouteResult { IsSuccessful = false }; 
            }

            while (previousNodes.ContainsKey(step))
            {
                path.Insert(0, step);
                step = previousNodes[step];
            }
            path.Insert(0, request.StartNode);

            return new RouteResult
            {
                Path = path,
                TotalCost = distances[request.DestinationNode],
                IsSuccessful = true
            };
        }
    }
}