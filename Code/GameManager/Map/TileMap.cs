using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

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
	public Vector2I chunkSize;

	[Export]
	public int tileSize = 16;

	[Export]
	public int startTunelLenght = 50;


	private FastNoiseLite fastNoiseLite = new FastNoiseLite();
	private FastNoiseLite biomeFastNoiseLite = new FastNoiseLite();
	private RandomNumberGenerator rgb = new RandomNumberGenerator();

	private TileType[,] _map;
	private float[,] _seenTiles;

	public TileTypeClass[,] TileInfoMap;
	private MapChunk[,] chunkBuffer;

	private List<MapObject> mapObjectList;
	private MapChunk activeChunk;

	private PackedScene chunkScene = GD.Load<PackedScene>("res://Scenes/mapChunk.tscn");

	



	public override void _Process(double delta)
	{

	}

	public Vector2 GenerateMap()
	{
		rgb.Seed = (ulong)seed;
		_map = new TileType[width, height];
		TileInfoMap = new TileTypeClass[width, height];

		fastNoiseLite.Seed = seed;

		fastNoiseLite.NoiseType = FastNoiseLite.NoiseTypeEnum.Simplex;
		fastNoiseLite.Frequency = frequency;

		biomeFastNoiseLite.Seed = seed;
		biomeFastNoiseLite.NoiseType = FastNoiseLite.NoiseTypeEnum.Perlin;
		biomeFastNoiseLite.Frequency = frequency;

		GD.Print("Generating world with paramenters: " + "seed: " + seed + "min Threshold: " + thresholdMax + " ,max thresold: " + thresholdMax + "width: " + width);
		//First Iteration: Generate 3 gradient Radiuses of noise
		for (int x = 0; x < width; x++)
		{

			for (int y = 0; y < height; y++)
			{
				float absNoise = fastNoiseLite.GetNoise2D(x, y);


				float testNoise = MapGenerator.RidgedMultifractalNoise(absNoise, 80, 1.1f, 0.65f, 1, frequency);

				testNoise = 1 - testNoise;

				
				TileInfoMap[x, y] = new TileTypeClass();
				TileInfoMap[x, y].noiseValue = testNoise;


				float biomeNoise = biomeFastNoiseLite.GetNoise2D(x, y);

				if (biomeNoise > 0.1)
				{
					TileInfoMap[x, y].djikstraValue = 1;
					TileInfoMap[x, y].biome = 1;
				}
				absNoise = testNoise;
				//Create  gradients in 3 point on y axis
				float[] threshold = new float[3];
				//threshold[0] = CalculateRadialGradient(new Vector2(x, y), new Vector2(width / 9 * 2, height / 2), CaveRadius);
				threshold[1] = MapGenerator.CalculateRadialGradient(new Vector2(x, y), new Vector2(width / 9 * 4.5f, height / 2), CaveRadius, thresholdMin, thresholdMax);
				threshold[2] = MapGenerator.CalculateRadialGradient(new Vector2(x, y), new Vector2(width / 9 * 7, height / 2), CaveRadius, thresholdMin, thresholdMax);


				// if noise is greater then all of thressholds, make wall
				if (absNoise > threshold[1] && absNoise > threshold[2])
				{
					_map[x, y] = TileType.WallNoCollision;
				}

			}

		}

		//Smooting of the map
		GD.Print("Generator: Smoothing Started...");
		for (int i = 0; i < smoothingIterations; i++)
		{
			Smoothing();
		}
		GD.Print("Smoothing ended after " + smoothingIterations + " iterations.");


		/*
		*	Second Iteration: Make Player Start Position and start for djikstra mapping
		* 	End and boss fight position
		*	use djikstra path to make sure they are avigable
		*/
		int maxX = 0;
		int minY = height;
		Vector2I startPos = Vector2I.Zero;
		Vector2I endPos = Vector2I.Zero;
		Vector2I bossPos = new Vector2I((int)(0.8f * width), (int)(0.8f * height));

		//start: most hight-right;
		for (int x = (int)(width * 0.75f); x < width; x++)
		{
			for (int y = 0; y < (int)(height * 0.5); y++)
			{
				if (_map[x, y] == 0 && x > maxX && y < minY)
				{
					startPos = new Vector2I(x, y);
					maxX = x;
					minY = y;

				}
			}
		}

		maxX = 0;
		minY = height;
		for (int x = 0; x < (int)(width * 0.50f); x++)
		{
			for (int y = (int)(height * 0.5); y < height; y++)
			{
				if (_map[x, y] == 0 && x > maxX && y < minY)
				{
					endPos = new Vector2I(x, y);
					maxX = x;
					minY = y;

				}
			}
		}





		List<Vector2I> pathA = DijkstraPath(startPos, endPos);
		List<Vector2I> pathB = DijkstraPath(endPos, bossPos);
		List<Vector2I> path = pathA.Concat(pathB).Skip(1).ToList();
		//TileInfoMap[startPos.X, startPos.Y].djikstraValue = 2;

		foreach (Vector2I p in path)
		{
			//TileInfoMap[p.X, p.Y].djikstraValue = 2;

			for (int x = -2; x <2; x++)
			{
				for (int y = -2; y < 2; y++)
				{
					_map[p.X + x, p.Y + y] = 0;
				}
			}
		}
		//Fourth Iteration: Get biggest Cave Region and clean up the rest of them
		List<Vector2I> mainCave = GetBiggestRegion();

		for (int x = 0; x < width; x++)
		{

			for (int y = 0; y < height; y++)
			{
				_map[x, y] = TileType.WallNoCollision;
			}
		}
		foreach (Vector2I coord in mainCave)
		{
			_map[coord.X, coord.Y] = TileType.Empty;
		}



		//TileInfoMap[bossPos.X, bossPos.Y].djikstraValue = 1;
		//Set Tunel				TileInfoMap[x, y] = new TileTypeClass();

		//Start Tunel	
		int tunelHeight = 6;
		List<Vector2I> takenVec = new List<Vector2I>();
		for (int x = startPos.X; x < startPos.X + startTunelLenght; x++)
			for (int y = startPos.Y; y < startPos.Y + tunelHeight; y++)
			{ _map[x, y] = 0; takenVec.Add(new Vector2I(x, y)); }

		//End Tunel
		for (int x = endPos.X - startTunelLenght; x < endPos.X; x++)
			for (int y = endPos.Y; y < endPos.Y + tunelHeight; y++)
			{ _map[x, y] = 0; takenVec.Add(new Vector2I(x, y));}		


		Vector2 playerStartPosition = new Vector2(startPos.X + startTunelLenght - 5, startPos.Y+tunelHeight-1);


		//Setting the objects

		int caveMaxX = 0;
		int caveMinX = width;
		int caveMaxY = 0;
		int caveMinY = height;


		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				TileInfoMap[x, y].type = _map[x, y];
				if (TileInfoMap[x, y].type != 0) continue;

				if (x > caveMaxX) caveMaxX = x;
				if (x < caveMinX) caveMinX = x;

				if (y > caveMaxY) caveMaxY = y;
				if (y < caveMinY) caveMinY = y;
			}
		}

		mapObjectList = new List<MapObject>();
		FitPrefabs(caveMaxX, caveMinX, caveMaxY, caveMinY, takenVec);
		GD.Print("Placed: ", mapObjectList.Count(), " objects.");


		//Creating classes
		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				Vector2I dir = TileDirection.None;
				if (_map[x, y] == TileType.WallNoCollision) // innerCave
				{
					//if (TileInfoMap[x, y].noiseValue < 0.5) TileInfoMap[x, y].djikstraValue = 1 ;
					int[,] nb = GetNeighbouringTiles(x, y);

					if (nb[0, 1] == 0 || nb[1, 0] == 0 || nb[2, 1] == 0 || nb[1, 2] == 0 || nb[0, 2] == 0
					|| nb[0, 0] == 0 || nb[0, 1] == 0 || nb[2, 0] == 0 || nb[2, 2] == 0)
					{
						_map[x, y] = TileType.WallCollision;

						if (nb[0, 1] == 0 && nb[1, 0] == 0 && nb[2, 1] == 0) dir = TileDirection.AloneUp;
						else if (nb[0, 1] == 0 && nb[1, 2] == 0 && nb[2, 1] == 0) dir = TileDirection.AloneDown;
						else if (nb[0, 1] == 0 && nb[1, 2] == 0 && nb[1, 0] == 0) dir = TileDirection.AloneLeft;
						else if (nb[2, 1] == 0 && nb[1, 2] == 0 && nb[1, 0] == 0) dir = TileDirection.AloneRight;

						else if (nb[0, 1] == 0 && nb[1, 0] == 0) dir = TileDirection.UpLeft;
						else if (nb[0, 1] == 0 && nb[1, 2] == 0) dir = TileDirection.UpRight;
						else if (nb[2, 1] == 0 && nb[1, 0] == 0) dir = TileDirection.DownLeft;
						else if (nb[2, 1] == 0 && nb[1, 2] == 0) dir = TileDirection.DownRight;
						else if (nb[0, 1] == 0) dir = TileDirection.Left;
						else if (nb[2, 1] == 0) dir = TileDirection.Right;
						else if (nb[1, 0] == 0) dir = TileDirection.Up;
						else if (nb[1, 2] == 0) dir = TileDirection.Down;

					}
				}
				
				TileInfoMap[x, y].vecDirection = dir;
				TileInfoMap[x, y].type = _map[x, y];
			}
		}

		return playerStartPosition * tileSize;
		//return Vector2.Zero;
	}



	public void GenerateChunks()
	{
		activeChunk = null;
		chunkBuffer = new MapChunk[width / chunkSize.X, height / chunkSize.Y];
		_seenTiles = new float[width, height];


		for (int iX = 0, x = 0; x < width; x += chunkSize.X, iX++)
		{

			for (int iY = 0, y = 0; y < height; y += chunkSize.Y, iY++)
			{
				var instace = chunkScene.Instantiate();

				MapChunk _chunk = (MapChunk)instace;
				AddChild(_chunk);
				_chunk.Position = new Vector2(x, y) * tileSize;
				TileTypeClass[,] mapChunk = GetSubSetMap(x, y, chunkSize.X, chunkSize.Y);

				chunkBuffer[iX, iY] = _chunk;


				_chunk.CreateChunk(chunkSize.X, chunkSize.Y, tileSize, new Vector2I(iX, iY), mapChunk, mapObjectList, seed);


			}
		}
	}


	public void ChunkSystem(Vector2 playerPos)
	{
		//Inicialization
		if (activeChunk == null)
		{
			GD.Print("Init Chunk System");
			float distance = 10000000;
			foreach (MapChunk chunk in chunkBuffer)
			{
				//GD.Print(distance);
				if (distance > playerPos.DistanceTo(chunk.GetRealCenter()))
				{
					distance = playerPos.DistanceTo(chunk.GetRealCenter());
					activeChunk = chunk;
				}
				chunk.SetActive(false);
			}
			return;
		}

		//Check only chunks close to player 
		Vector2I activePos = activeChunk.GetPosWorld();
		//if not
		if (!activeChunk.isInChunk(playerPos))
		{

			for (int x = activePos.X - 1; x <= activePos.X + 1; x++)
			{
				for (int y = activePos.Y - 1; y <= activePos.Y + 1; y++)
				{

					if (!isValidChunk(x, y)) continue;

					if (chunkBuffer[x, y].isInChunk(playerPos))
					{

						activeChunk = chunkBuffer[x, y];
						activeChunk.SetActive(true);
					}

					chunkBuffer[x, y].SetActive(false);
				}
			}
		}

		activePos = activeChunk.GetPosWorld();
		bool showFogFlag = false;
		for (int x = activePos.X - 1; x <= activePos.X + 1; x++)
		{
			for (int y = activePos.Y - 1; y <= activePos.Y + 1; y++)
			{

				if (!isValidChunk(x, y)) continue;

				chunkBuffer[x, y].SetActive(true);
				if (x == activePos.X - 1 && showFogFlag == false)
				{

					chunkBuffer[x, y].ImageSampler(GetSubSetMapSeen(chunkBuffer[x, y].GetFirstRealTile().X,
															chunkBuffer[x, y].GetFirstRealTile().Y, chunkSize.X * 3, chunkSize.Y * 3));
					showFogFlag = true;
				}
				else chunkBuffer[x, y].DisableFog();
			}
		}
	}


	public void RevealArea(Vector2 centerPos, int maxDistance)
	{
		//dx * dx + dy * dy <= radius * radius
		Vector2I start = (Vector2I)(centerPos / new Vector2(tileSize, tileSize));
		bool[,] visited = new bool[width, height];
		Queue<(Vector2I pos, int dist)> queue = new();
		queue.Enqueue((start, 0));
		visited[start.X, start.Y] = true;

		while (queue.Count > 0)
		{
			var (current, dist) = queue.Dequeue();

			if (dist > maxDistance)
				continue;

			if (isInBounds(current.X, current.Y))
				_seenTiles[current.X, current.Y] = 1.0f;

			// Four-way movement (up, down, left, right)
			foreach (var dir in new Vector2I[] {
			new(1, 0), new(-1, 0), new(0, 1), new(0, -1)
		})
			{
				Vector2I next = current + dir;
				if (!isInBounds(next.X, next.Y)) continue;
				if (visited[next.X, next.Y]) continue;

				// Only expand into non-blocked tiles
				if (_map[next.X, next.Y] != TileType.WallNoCollision)
				{
					queue.Enqueue((next, dist + 1));
					visited[next.X, next.Y] = true;
				}
				else if (_map[next.X, next.Y] == TileType.WallNoCollision)
				{
					_seenTiles[next.X, next.Y] = 1.0f;


				}
			}
		}

	}

	public List<Vector2I> DijkstraPath(Vector2I startPoint, Vector2I goalPoint)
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
				int proximityCost = CalculateWallProximityCost(next);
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

	//Generation
	private void Smoothing()
	{
		TileType[,] tempMap = new TileType[width, height];
		for (int x = 0; x < width; x++)
		{

			for (int y = 0; y < height; y++)
			{
				if (GetNeighbouringTilesCount(x, y) > smoothingThreshold)
				{
					tempMap[x, y] = TileType.WallNoCollision;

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
				if (_map[x, y] == TileType.WallNoCollision || visited[x, y] == 1) continue;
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


	public int GetTyleType(int x, int y)
	{
		if (!isInBounds(x, y)) return -1;
		return (int)_map[x, y];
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
					count += (int)_map[nX, nY];      //if wall count up
				}
				else
					count++;
			}
		}

		return count;
	}


	//TODO try to fit it
	public void FitPrefabs(int maxX, int minX, int maxY, int minY, List<Vector2I> takenStart)
	{
		bool[,] tileTaken = new bool[width, height];

		foreach (Vector2I tak in takenStart)
		{
			tileTaken[tak.X, tak.Y] = true;
		}
		

		for (int x = minX; x < maxX; x++)
		{

			for (int y = minY; y < maxY; y++)
			{
				foreach (MapPrefab prefab in MapPrefabs.allPrefabs)
				{
					if (!CanPlaceHere(prefab.prefabTiles, tileTaken, x, y)) continue;
					TileTypeClass[,] submap = GetSubSetMap(x, y, prefab.width, prefab.height);
					if (submap != null && MapGenerator.PrefabFit(prefab.prefabTiles,prefab.biome, submap) > prefab.neededCorealtion)
					{
						foreach (MapObject obj in prefab.prefabObjects)
						{
							MapObject copyObj = obj.Clone();
							mapObjectList.Add(copyObj);
							mapObjectList.Last().localPosition = new Vector2I(x, y) + obj.localPosition;
						}

						// Mark tiles as taken
						int prefabWidth = prefab.prefabTiles.GetLength(0);
						int prefabHeight = prefab.prefabTiles.GetLength(1);

						for (int i = 0; i < prefabWidth; i++)
						{
							for (int j = 0; j < prefabHeight; j++)
							{
								int tx = x + i;
								int ty = y + j;

								if (tx < width && ty < height)
									tileTaken[tx, ty] = true;
							}
						}
						break;
					}

				}
			}
		}
	}


	private bool CanPlaceHere(TileType[,] prefab, bool[,] taken, int offsetX, int offsetY)
	{
		int prefabWidth = prefab.GetLength(0);
		int prefabHeight = prefab.GetLength(1);

		for (int x = 0; x < prefabWidth; x++)
		{
			for (int y = 0; y < prefabHeight; y++)
			{
				int mapX = offsetX + x;
				int mapY = offsetY + y;

				if (mapX >= width || mapY >= height || taken[mapX, mapY])
					return false;
			}
		}

		return true;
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
					nb[bX, bY] = (int)_map[nX, nY];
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

	public bool isValidChunk(int x, int y)
	{
		if (x < 0 || x > chunkBuffer.GetLength(0) - 1 || y < 0 || y > chunkBuffer.GetLength(1) - 1)
		{
			return false;
		}
		else return true;
	}

	private List<Vector2I> GetRegion(int x, int y)
	{
		List<Vector2I> tempList = new List<Vector2I>();
		int[,] flags = new int[width, height];
		int tileType = (int)_map[x, y];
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
					if (flags[nX, nY] != 0 || (int)_map[nX, nY] != tileType) continue;

					flags[nX, nY] = 1;
					queue.Enqueue(new Vector2I(nX, nY));


				}
			}

		}
		return tempList;

	}

	//private void AddDecals()


	public TileTypeClass[,] GetSubSetMap(int startX, int startY, int width, int height)
	{
		TileTypeClass[,] subSet = new TileTypeClass[width, height];

		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				int mapX = startX + i;
				int mapY = startY + j;

				if (!isInBounds(mapX, mapY)) return null;

				subSet[i, j] = TileInfoMap[mapX, mapY];


			}
		}

		return subSet;
	}



	public float[,] GetSubSetMapSeen(int startX, int startY, int width, int height)
	{
		float[,] subSet = new float[width, height];
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				if (!isInBounds(startX + i, startY + j))
				{
					subSet[i, j] = 1.0f;
				}
				else subSet[i, j] = _seenTiles[startX + i, startY + j];
			}
		}

		return subSet;
	}


	private int CalculateWallProximityCost(Vector2I pos)
	{
		int penalty = 0;

		for (int dx = -3; dx <= 3; dx++)
		{
			for (int dy = -3; dy <= 3; dy++)
			{
				if (dx == 0 && dy == 0) continue;

				int nx = pos.X + dx;
				int ny = pos.Y + dy;
				if (!isInBounds(nx, ny)) continue;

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

}

