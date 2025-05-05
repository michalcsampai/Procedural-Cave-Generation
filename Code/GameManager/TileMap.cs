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
public struct MapInfo
{
    public int height;
    public int width;
    public int seed;
    public float thresholdMin;
    public float thresholdMax;
    public float frequency;
    public int CaveRadius;
    public int smoothingThreshold;
    public int smoothingIterations;

    public MapInfo(
        int height,
        int width,
        int seed,
        float thresholdMin,
        float thresholdMax,
        float frequency,
        int caveRadius,
        int smoothingThreshold,
        int smoothingIterations)
    {
        this.height = height;
        this.width = width;
        this.seed = seed;
        this.thresholdMin = thresholdMin;
        this.thresholdMax = thresholdMax;
        this.frequency = frequency;
        this.CaveRadius = caveRadius;
        this.smoothingThreshold = smoothingThreshold;
        this.smoothingIterations = smoothingIterations;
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

	}
	private void UnloadChunk(Vector2I _chunk)
	{

	}


	private void isInLoadedChunk(Vector2I _pos)
	{

	}

	public bool isInBounds(int x, int y)
	{
		return x < 0 || x > width - 1 || y < 0 || y > height - 1;
	}
}
