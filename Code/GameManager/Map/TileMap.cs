using Godot;
using Godot.Collections;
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
	private RandomNumberGenerator rgb = new RandomNumberGenerator();

	private TileType[,] _map;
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
				float testNoise = MapGenerator.RidgedMultifractalNoise(absNoise, 80, 1.1f, 0.65f, 1, frequency);

				testNoise = 1 - testNoise;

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



		//Second Iteration: Get biggest Cave Region and clean up the rest of them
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



		//Third Iteration, find min max for  

		int caveMaxX = 0;
		int caveMinX = width;
		int caveMaxY = 0;
		int caveMinY = height;


		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				if (x > caveMaxX) caveMaxX = x;
				if (x < caveMinX) caveMinX = x;

				if (y > caveMaxY) caveMaxY = y;
				if (y < caveMinY) caveMinY = y;
			}
		}

		//Setting the objects
				mapObjectList = new List<MapObject>();
		FitPrefabs(caveMaxX, caveMinX, caveMaxY, caveMinY);
		GD.Print("Placed: ", mapObjectList.Count(), " objects.");

		//Fourth Iteration: Make Player Start Position


		int maxX = 0;
		int minY = height;
		Vector2I startPos = Vector2I.Zero;

		for (int x = (int)(width * 0.80f); x < width; x++)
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

		for (int x = startPos.X; x < startPos.X + startTunelLenght; x++)
		{
			for (int y = startPos.Y; y < startPos.Y + 5; y++)
			{
				_map[x, y] = 0;
			}
		}
		Vector2 playerStartPosition = new Vector2(startPos.X + startTunelLenght - 5, startPos.Y + 5);




		//Setting border tiles
		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				if (_map[x, y] == TileType.WallNoCollision) // innerCave
				{
					int[,] nb = GetNeighbouringTiles(x, y);
					//if (nb[0, 1] == 0 || nb[1, 0] == 0 || nb[2, 1] == 0 || nb[1, 2] == 0)
					if (nb[0, 1] == 0 || nb[1, 0] == 0 || nb[2, 1] == 0 || nb[1, 2] == 0)
					{
						_map[x, y] = TileType.WallCollision;
					}
				}
			}
		}


		return playerStartPosition * tileSize;
	}



	public void GenerateChunks()
	{
		activeChunk = null;
		chunkBuffer = new MapChunk[width / chunkSize.X, height / chunkSize.Y];


		for (int iX = 0, x = 0; x < width; x += chunkSize.X, iX++)
		{

			for (int iY = 0, y = 0; y < height; y += chunkSize.Y, iY++)
			{
				var instace = chunkScene.Instantiate();

				MapChunk _chunk = (MapChunk)instace;
				AddChild(_chunk);
				_chunk.Position = new Vector2(x, y) * tileSize;
				TileType[,] mapChunk = GetSubSetMap(x, y, chunkSize.X, chunkSize.Y);

				chunkBuffer[iX, iY] = _chunk;


				_chunk.CreateChunk(chunkSize.X, chunkSize.Y, tileSize, new Vector2I(iX, iY), mapChunk, mapObjectList);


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
		for (int x = activePos.X - 1; x <= activePos.X + 1; x++)
		{
			for (int y = activePos.Y - 1; y <= activePos.Y + 1; y++)
			{

				if (!isValidChunk(x, y)) continue;

				chunkBuffer[x, y].SetActive(true);

			}
		}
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
	public void FitPrefabs(int maxX,int minX,int maxY,int minY)
	{
		bool[,] tileTaken = new bool[width, height];
		for (int x = minX; x < maxX; x++)
		{

			for (int y = minY; y < maxY; y++)
			{
				foreach (MapPrefab prefab in MapPrefabs.allPrefabs)
				{
					if (!CanPlaceHere(prefab.prefabTiles, tileTaken, x, y)) continue;
					TileType[,] submap = GetSubSetMap(x, y, prefab.width, prefab.height);

					if (submap != null && MapGenerator.PrefabFit(prefab.prefabTiles, submap) > prefab.neededCorealtion)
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


	public TileType[,] GetSubSetMap(int startX, int startY, int width, int height)
	{
		TileType[,] subSet = new TileType[width, height];
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				if (!isInBounds(i, j)) return null;
				subSet[i, j] = _map[startX + i, startY + j];
			}
		}

		return subSet;
	}
}