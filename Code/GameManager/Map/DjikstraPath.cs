using System;
using Godot;
using System.Collections.Generic;


public class DijkstraPath
{
    int width;
    int height;

    public DijkstraPath(int _width, int _height)
    {
        width = _width;
        height = _height;
    }

    public List<Vector2I> DijkstraPathSolver(Vector2I startPoint, Vector2I goalPoint, TileType[,] _map)
    {
        int[,] costMap = new int[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                costMap[x, y] = int.MaxValue;

        Dictionary<Vector2I, Vector2I> cameFrom = new();
        PriorityQueue<Vector2I, int> frontier = new(); // Requires .NET 6+

        frontier.Enqueue(startPoint, 0);
        costMap[startPoint.X, startPoint.Y] = 0;

        while (frontier.Count > 0)
        {
            var current = frontier.Dequeue();

            if (current == goalPoint)
            {
                // Reconstruct path
                List<Vector2I> path = new();
                Vector2I node = goalPoint;
                while (node != startPoint)
                {
                    path.Add(node);
                    node = cameFrom[node];
                }
                path.Add(startPoint);
                path.Reverse();
                return path;
            }

            foreach (var dir in new Vector2I[] {
            new(1, 0), new(-1, 0), new(0, 1), new(0, -1)
        })
            {
                Vector2I next = current + dir;
                if (!isInBounds(next.X, next.Y)) continue;

                // Base cost: walls are expensive, normal tiles are cheap
                int baseCost = (_map[next.X, next.Y] == TileType.WallNoCollision) ? 50 : 1;

                // Extra cost for being near walls
                int proximityCost = CalculateWallProximityCost(next, _map);
                int newCost = costMap[current.X, current.Y] + baseCost + proximityCost;

                if (newCost < costMap[next.X, next.Y])
                {
                    costMap[next.X, next.Y] = newCost;
                    frontier.Enqueue(next, newCost);
                    cameFrom[next] = current;
                }
            }
        }

        return null; // No path found
    }


    private int CalculateWallProximityCost(Vector2I pos, TileType[,] _map)
    {
        int penalty = 0;

        for (int dx = -3; dx <= 3; dx++)
        {
            for (int dy = -3; dy <= 3; dy++)
            {
                if (dx == 0 && dy == 0) continue;

                int nx = pos.X + dx;
                int ny = pos.Y + dy;
                if (!isInBounds(nx,ny)) continue;

                if (_map[nx, ny] == TileType.WallNoCollision)
                {
                    int dist = Math.Abs(dx) + Math.Abs(dy); // Manhattan distance
                    if (dist == 1) penalty += 25;
                    else if (dist == 2) penalty += 10;
                    else if (dist == 3) penalty += 5;
                }
            }
        }

        return penalty;
    }

    	public bool isInBounds(int x, int y)
	{
		if (x < 0 || x > width - 1 || y < 0 || y > height - 1)
		{
			return false;
		}
		else return true;
	}
}