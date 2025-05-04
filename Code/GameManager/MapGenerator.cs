using Godot;
using System;
using System.Collections.Generic;





public partial class MapGenerator
{

	private int height;
	private int width;

	private Vector2I chunkSize;
	private float thresholdMin = 0; //0

	private float thresholdMax = 0.72f; //0.4

	private float frequency = 0.007f;

	private int CaveRadius = 600;
	private int smoothingThreshold;

	private int smoothingIterations;

	private int[,] _map;


	public FastNoiseLite fastNoiseLite = new FastNoiseLite();
	public RandomNumberGenerator rgb = new RandomNumberGenerator();

	public MapGenerator()
	{

	}






	public int[,] GenerateMap(ulong seed)
	{
		//ready

		rgb.Seed = seed;
		Vector2I numberChunks = new Vector2I(width / chunkSize.X, height / chunkSize.Y);

		_map = new int[width, height];

		//ChunkGeneration
		for (int x = 0; x < width / chunkSize.X; x++)
		{
			for (int y = 0; y < height / chunkSize.Y; y++)
			{
				UnLoadedChunks.Add(new Vector2I((int)(width / numberChunks.X * (0.5f + x)), (int)(height / numberChunks.Y * (y + 0.5f))));
			}
		}

		fastNoiseLite.Seed = seed;

		fastNoiseLite.NoiseType = FastNoiseLite.NoiseTypeEnum.Simplex;
		fastNoiseLite.Frequency = frequency;


		GD.Print("Generating world with paramenters: " + "min Threshold: " + thresholdMax + " ,max thresold: " + thresholdMax + "width: " + width);
		//First Iteration: Genrate 3 gradient Radiuses of noise
		for (int x = 0; x < width; x++)
		{

			for (int y = 0; y < height; y++)
			{
				float absNoise = fastNoiseLite.GetNoise2D(x, y);
				float testNoise = RidgedMultifractalNoise(absNoise, 80, 1.1f, 0.65f, 1);

				testNoise = 1 - testNoise;

				absNoise = testNoise;


				//Create  gradients in 3 point on y axis
				float[] threshold = new float[3];
				//threshold[0] = CalculateRadialGradient(new Vector2(x, y), new Vector2(width / 9 * 2, height / 2), CaveRadius);
				threshold[1] = CalculateRadialGradient(new Vector2(x, y), new Vector2(width / 9 * 4.5f, height / 2), CaveRadius);
				threshold[2] = CalculateRadialGradient(new Vector2(x, y), new Vector2(width / 9 * 7, height / 2), CaveRadius);


				// if noise is greater then all of thressholds, make wall
				if (absNoise > threshold[1] && absNoise > threshold[2])
				{
					_map[x, y] = 1; //1 for wall;
				}

			}

		}

		//Smooting of the map
		GD.Print("Smoothing Started...");
		for (int i = 0; i < smoothingIterations; i++)
		{
			Smoothing();
		}
		GD.Print("Smoothing ended after " + smoothingIterations + " iterations.");



		//Second Iteration: Get biggest Cave Region and clean up the rest of them
		List<Vector2I> mainCave = GetBiggestRegion();

		for (int x = 0; x < width; x++)
		{

			for (int y = 0; y < height; y++)
			{
				_map[x, y] = 1;
			}
		}
		foreach (Vector2I coord in mainCave)
		{
			_map[coord.X, coord.Y] = 0;
		}


		//Third Iteration: Make Player Start Position
		//GenerateTunel(playerStart, -1);



		//Fourth Iteration: Mid tunnel creation (End Game)
		GenerateTunel(new Vector2I(width / 4 * 1, height / 2), 1);





		//Setting border tiles
		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				if (_map[x, y] == 1) // innerCave
				{
					int[,] nb = GetNeighbouringTiles(x, y);
					if (nb[0, 1] == 0 || nb[1, 0] == 0 || nb[2, 1] == 0 || nb[1, 2] == 0)
					{
						_map[x, y] = 2; // caveBorder

					}

				}


			}
		}

		
		return _map;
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
	}



	private void GenerateTunel(Vector2I startPos, int orien)
	{
		int tunnelWidth = startPos.X;
		int radius = 7;
		while (true)
		{
			int indicateTile;
			if (!isInBounds(tunnelWidth, startPos.Y)) return;   //if tile exist
			indicateTile = _map[tunnelWidth, startPos.Y];

			for (int i = 0; i < 5; i++)
			{
				_map[tunnelWidth, startPos.Y + i] = 0;

			}
			//if we find main cave
			if (indicateTile == 0)
			{
				int centerX = tunnelWidth;
				int centerY = startPos.Y + radius / 2;

				// Generate a circular room by iterating through a square bounding box and applying the circle equation
				for (int x = centerX - radius; x <= centerX + radius; x++)
				{
					for (int y = centerY - radius; y <= centerY + radius; y++)
					{
						// Check if the point (x, y) is inside the circle
						if ((x - centerX) * (x - centerX) + (y - centerY) * (y - centerY) <= radius * radius)
						{
							// Set the tile inside the circle to 0 (room)
							if (isInBounds(x, y)) _map[x, y] = 0;
						}
					}
				}
				break;
			}
			tunnelWidth = tunnelWidth + orien;

		}
	}


	private bool isInBounds(int x, int y)
	{
		return x < 0 || x > width - 1 || y < 0 || y > height - 1;
	}
	private int GetNeighbouringTilesCount(int x, int y)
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

	private int[,] GetNeighbouringTiles(int x, int y)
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
	private List<Vector2I> GetBiggestRegion()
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



	private float CalculateRadialGradient(Vector2 point, Vector2 center, float radius)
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

}

