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

	private List<Vector2I> LoadedChunks;
	private GameManager _gameManager;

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



	//Generation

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
		return x < 0 || x > width - 1 || y < 0 || y > height - 1;
	}
}
