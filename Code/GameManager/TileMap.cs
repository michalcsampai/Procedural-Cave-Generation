using Godot;
using System;
using System.Collections.Generic;

public struct SpawnPoint
{
	public Vector2 Position;
	public bool active;
	public bool used;

	public SpawnPoint(Vector2 _pos)
	{
		Position = _pos;
		active = false;
		used = false;
	}
}

public partial class TileMap : Node2D
{
	[Export]
	public int height = 512;
	[Export]
	public int width = 1024;

	[Export]
	public int seed = 128;

	[Export]
	public float thresholdMin = 0; //0

	[Export]
	public float thresholdMax = 0.72f; //0.4

	[Export]
	public float frequency = 0.007f;

	[Export]
	public int CaveRadius = 600;

	[Export]
	public int smoothingThreshold = 4;

	[Export]
	public int smoothingIterations = 16;

	[Export]
	public Vector2I playerStart;

	[Export]
	public Vector2I chunkSize;

	public List<SpawnPoint> SpawnPoints;

	public FastNoiseLite fastNoiseLite = new FastNoiseLite();
	public RandomNumberGenerator rgb = new RandomNumberGenerator();

	private List<Vector2I> LoadedChunks;
	private GameManager _gameManager;

	private int[,] _map;

	private List<Vector2I> UnLoadedChunks;
	private TileMapLayer coreLayer;
	private TileMapLayer decorLayer;


	private PackedScene stalagnate = GD.Load<PackedScene>("res://Scenes/Prefabs/MapComponents/stalagnate_up.tscn");


	private Vector2 oldPlayerPos;

	/// <summary>
	/// 0 - cave
	/// 1 - outer collision free cave
	/// 2 - cave border with collisions
	/// 
	/// 
	/// 5 - cave rocks;
	/// 6 -	cave rocks;
	/// 7 -	cave rocks;
	/// 8 - cave rocks;
	/// 
	/// </summary>
	/// <param name="delta"></param>

	public override void _Process(double delta)
	{
		if (_gameManager.status == GameStatus.OnePlayer)
		{
			ChunkSystem();
		}
	}



	public void GenerateMap(GameManager gm)
	{
		//ready
		SpawnPoints = new List<SpawnPoint>();
		coreLayer = FindChild("CoreLayer") as TileMapLayer;
		decorLayer = FindChild("DecorLayer") as TileMapLayer;




		rgb.Seed = (ulong)seed;
		LoadedChunks = new List<Vector2I>();
		UnLoadedChunks = new List<Vector2I>();
		Vector2I numberChunks = new Vector2I(width / chunkSize.X, height / chunkSize.Y);

		_gameManager = gm;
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
		//First Iteration: Generate 3 gradient Radiuses of noise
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
		GenerateTunel(playerStart, -1);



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

		//Find Enemy Spawn points
		int range = 3;
		for (int x = 0; x < width; x++)
		{

			for (int y = playerStart.Y + 10; y < height; y++)
			{

				if (GetTyleType(x, y) == 2 && GetTyleType(x, y - 1) == 0) // innerCave
				{
					bool isValidSpPointFlag = true;
					for (int i = -range; i < range; i++)
					{

						if (GetTyleType(x + i, y) != 2 || GetTyleType(x + i, y - 1) != 0)
						{

							isValidSpPointFlag = false;
							break;
						}
					}
					if (isValidSpPointFlag)
					{
						SpawnPoint sp = new SpawnPoint(coreLayer.MapToLocal(new Vector2I(x, y - 1)));
						SpawnPoints.Add(sp);
					}
				}



				//Stalagnates
				if (GetTyleType(x, y) == 2 && GetTyleType(x, y + 1) == 0) // innerCave
				{
					range = 2;
					bool isValidStPointFlag = true;
					for (int i = -range; i < range; i++)
					{
						if (GetTyleType(x + i, y) != 2)
						{
							isValidStPointFlag = false;
							break;
						}
						else
						{
							for (int j = 1; j < 4; j++)
							{
								if (GetTyleType(x + i, y + j) != 0)
								{
									isValidStPointFlag = false;
									break;
								}
							}
						}

					}
					if (isValidStPointFlag)
					{
						//GD.Print("Spawning stalagnates");
						var instace = stalagnate.Instantiate();

						Node2D _enemy = (Node2D)instace;
						AddChild(_enemy);
						_enemy.Position = coreLayer.MapToLocal(new Vector2I(x, y + 1));
						x++;
					}
				}



			}
		}

		//experiment
		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				if (GetTyleType(x, y) == 2 && GetTyleType(x, y - 1) == 0)
				{

					int rand = rgb.RandiRange(0, 16);
					switch (rand)
					{
						case 0:
							_map[x, y - 1] = 5;
							break;
						case 1:
							_map[x, y - 1] = 6;
							break;
						case 2:
							_map[x, y - 1] = 7;
							break;
						case 3:
							_map[x, y - 1] = 8;
							break;
						default:
							break;
					}

				}
			}
		}



		//if spectator just generate all chunks
		if (_gameManager.status == GameStatus.Spectator)
		{
			for (int x = 0; x < width; x++)
			{

				for (int y = 0; y < height; y++)
				{
					switch (_map[x, y])
					{

						case 0:
							coreLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 2));
							break;
						case 1:
							coreLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 1));
							break;
						case 2:
							coreLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 0));
							break;
						default:
							coreLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 2));
							break;
					}
				}
			}
		}

	}

	public Vector2 GetRealPos(Vector2I pos)
	{
		return coreLayer.MapToLocal(pos);
	}
	public Vector2 FindValidPos(Vector2 _pos)
	{

		Vector2I positionDown = coreLayer.LocalToMap(ToLocal(_pos));

		while (true)
		{
			// 0 -> height
			if (isInBounds(positionDown.X, positionDown.Y) && isInBounds(positionDown.X, positionDown.Y + 1))
			{
				if (_map[positionDown.X, positionDown.Y] == 0 && _map[positionDown.X, positionDown.Y + 1] == 2)
				{
					Vector2 rV = ToGlobal(coreLayer.MapToLocal(positionDown));
					rV.Y = rV.Y - chunkSize.Y / 2;
					return rV;
				}
				positionDown = new Vector2I(positionDown.X, positionDown.Y + 1);
			}
			else return new Vector2(-1, -1);


		}
		// If no valid position is found, return (-1, -1)
		//return new Vector2(-1, -1);
	}

	private void ChunkSystem()
	{
		Vector2 _playerPos = _gameManager.GetPlayerPosition();

		// Check if player position has changed
		if (_playerPos != oldPlayerPos)
		{
			oldPlayerPos = _playerPos;

			// Temporary lists to store chunks to load and unload
			List<Vector2I> chunksToLoad = new List<Vector2I>();
			List<Vector2I> chunksToUnload = new List<Vector2I>();

			// Check unloaded chunks to load
			foreach (Vector2I chunk in UnLoadedChunks)
			{
				if (_playerPos.DistanceTo(coreLayer.MapToLocal(chunk)) <= chunkSize.Y * 48)
				{
					chunksToLoad.Add(chunk);
				}
			}

			// Load the chunks and update the collections
			foreach (Vector2I chunk in chunksToLoad)
			{
				LoadChunk(chunk);
				UnLoadedChunks.Remove(chunk);
				LoadedChunks.Add(chunk);
			}

			// Check loaded chunks to unload
			foreach (Vector2I chunk in LoadedChunks)
			{
				if (_playerPos.DistanceTo(coreLayer.MapToLocal(chunk)) > chunkSize.Y * 48)
				{
					chunksToUnload.Add(chunk);
				}
			}

			// Unload the chunks and update the collections
			foreach (Vector2I chunk in chunksToUnload)
			{
				UnloadChunk(chunk);
				LoadedChunks.Remove(chunk);
				UnLoadedChunks.Add(chunk);
			}
		}


	}

	private void LoadChunk(Vector2I _chunk)
	{
		int sX = _chunk.X - chunkSize.X / 2;
		int sY = _chunk.Y - chunkSize.Y / 2;

		int mX = _chunk.X + chunkSize.X / 2;
		int mY = _chunk.Y + chunkSize.Y / 2;

		for (int x = sX; x < mX; x++)
		{

			for (int y = sY; y < mY; y++)
			{
				switch (_map[x, y])
				{
					case 0:
						coreLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 2));
						break;
					case 1:
						coreLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 1));
						break;
					case 2:
						coreLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 0));
						break;

					default:
						coreLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 2));
						break;
				}

				switch (_map[x, y])
				{
					case 5:
						decorLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 0));
						break;
					case 6:
						decorLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 1));
						break;
					case 7:
						decorLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(1, 0));
						break;
					case 8:
						decorLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(1, 1));
						break;
					default:
						break;
				}
			}
		}
	}
	private void UnloadChunk(Vector2I _chunk)
	{
		int sX = _chunk.X - chunkSize.X / 2;
		int sY = _chunk.Y - chunkSize.Y / 2;

		int mX = _chunk.X + chunkSize.X / 2;
		int mY = _chunk.Y + chunkSize.Y / 2;

		for (int x = sX; x < mX; x++)
		{

			for (int y = sY; y < mY; y++)
			{
				coreLayer.EraseCell(new Vector2I(x, y));
				decorLayer.EraseCell(new Vector2I(x, y));

			}
		}
	}


	private void isInLoadedChunk(Vector2I _pos)
	{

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

	public int GetTyleType(int x, int y)
	{
		if (!isInBounds(x, y)) return -1;
		return _map[x, y];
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

}
