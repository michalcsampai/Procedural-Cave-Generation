using Godot;
using System;
using System.Collections.Generic;





public partial class MapGenerator 
{

    private int height;
    private int width;

    public  MapGenerator()
    {

    }







/*


	//Generation
	private void Smoothing()
	{
		int[,] tempMap = new int[width, height];
		for (int x = 0; x < width; x++)
		{

			for (int y = 0; y < height; y++)
			{
				if (GetNeighbouringTilesCount(x, y) > smoothingThreshold)
				{
					tempMap[x, y] = 1;

				}
				else tempMap[x, y] = _map[x, y];
			}
		}
		_map = tempMap;
	}

	//Clean small caves 
	public List<Vector2I> GetBiggestRegion()
	{
		List<Vector2I> _bigCave = new List<Vector2I>();
		int[,] visited = new int[width, height];
		for (int x = 0; x < width; x++)
		{

			for (int y = 0; y < height; y++)
			{
				if (_map[x, y] == 1 || visited[x, y] == 1) continue;
				List<Vector2I> tempCave = GetRegion(x, y);
				foreach (Vector2I coord in tempCave)
				{
					visited[coord.X, coord.Y] = 1;
				}
				if (tempCave.Count > _bigCave.Count) _bigCave = tempCave;

			}
		}

		return _bigCave;
	}



	public float CalculateRadialGradient(Vector2 point, Vector2 center, float radius)
	{
		// Calculate the distance between the point and the center
		float distance = point.DistanceTo(center);

		// Normalize the distance by dividing by the radius
		float gradient = 1 - (distance / radius);
		// Clamp the value to be between 0 and 1
		gradient = Mathf.Clamp(gradient, thresholdMin, thresholdMax);

		// Make cubic gradient which is smoother than linear
		float cubic = Mathf.Pow(gradient, 2);




		return cubic;
	}


	public int GetNeighbouringTilesCount(int x, int y)
	{
		int count = 0;

		for (int nX = x - 1; nX <= x + 1; nX++)
		{
			for (int nY = y - 1; nY <= y + 1; nY++)
			{
				if (isInBounds(nX, nY))
				{
					if (nX == x && nY == y) continue;   //If center Tile
					count += _map[nX, nY];      //if wall count up
				}
				else
					count++;
			}
		}

		return count;
	}

	public int[,] GetNeighbouringTiles(int x, int y)
	{
		int[,] nb = new int[3, 3];
		int bX = 0;
		int bY = 0;
		for (int nX = x - 1; nX <= x + 1; nX++, bX++)
		{
			bY = 0;
			for (int nY = y - 1; nY <= y + 1; nY++, bY++)
			{

				if (isInBounds(nX, nY))
				{
					if (nX == x && nY == y) continue;   //If center Tile
					nb[bX, bY] = _map[nX, nY];
				}
				else
					nb[bX, bY] = 1;

			}
		}


		return nb;
	}

	public bool isInBounds(int x, int y)
	{
		if (x < 0 || x > width - 1 || y < 0 || y > height - 1)
		{
			return false;
		}
		else return true;
	}

	private List<Vector2I> GetRegion(int x, int y)
	{
		List<Vector2I> tempList = new List<Vector2I>();
		int[,] flags = new int[width, height];
		int tileType = _map[x, y];
		Queue<Vector2I> queue = new Queue<Vector2I>();
		queue.Enqueue(new Vector2I(x, y));
		flags[x, y] = 1;
		while (queue.Count > 0)
		{
			Vector2I current = queue.Dequeue();
			tempList.Add(current);

			for (int nX = current.X - 1; nX <= current.X + 1; nX++)
			{
				for (int nY = current.Y - 1; nY <= current.Y + 1; nY++)
				{
					if (!isInBounds(nX, nY)) continue;
					if (current.X != nX && current.Y != nY) continue;
					if (flags[nX, nY] != 0 || _map[nX, nY] != tileType) continue;

					flags[nX, nY] = 1;
					queue.Enqueue(new Vector2I(nX, nY));


				}
			}

		}
		return tempList;

	}


	public float RidgedMultifractalNoise(float noise, int octaves, float lacunarity, float gain, float offset)
	{
		float total = 0f;
		float amplitude = 1f;
		float maxValue = 0f;  // Normalizes result to a range of [0, 1]
		float frequencyScale = frequency;

		// Loop through the octaves
		for (int i = 0; i < octaves; i++)
		{
			// Generate the simplex noise at
			noise = Math.Abs(noise);          // Take absolute value
			noise = offset - noise;           // Invert the noise (higher values become ridges)
			noise *= noise;                   // Square to sharpen the ridges

			// Add the ridged noise to the total
			total += noise * amplitude;

			// Update maximum possible value (for normalization later)
			maxValue += amplitude;

			// Update amplitude and frequency for the next octave
			amplitude *= gain;          // Reduce amplitude for higher octaves
			frequencyScale *= lacunarity; // Increase frequency for higher octaves
		}

		// Normalize to range [0, 1]
		return total / maxValue;
	}

*/

}

