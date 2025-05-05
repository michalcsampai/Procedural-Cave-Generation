using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;



public enum GameStatus
{
	OnePlayer,
	Coop,
	Spectator
};
public partial class GameManager : Node2D
{


	[Export]
	public GameStatus status;

	[Export]
	public int maxEnemies;

	[Export]
	public int enemySpawnLenght;
	[Export]
	public Gun gun;
	[Export]
	public Gun gun2;
	public PlayerControler player;
	public CameraScript camera;
	public TileMap tileMap;
	public PackedScene ratEnemyPrefab = GD.Load<PackedScene>("res://Scenes/rat_enemy.tscn");
	public PackedScene skeletonEnemyPrefab = GD.Load<PackedScene>("res://Scenes/enemy_2.tscn");

	public PackedScene ropePrefab = GD.Load<PackedScene>("res://Scenes/Rope2D.tscn");
	public RandomNumberGenerator rng;
	private List<Enemy> enemyList;
	private List<SpawnPoint> spList;

	private TriggerPosition startPos;
	private TriggerPosition endPos;

	private UI_Manager uiManager;
	private RopeManager ropeManager;
	private Rope2D closestRope; 

	public override void _Ready()
	{
		rng = new RandomNumberGenerator();
		tileMap = FindChild("TileMap") as TileMap;
		player = FindChild("Player") as PlayerControler;
		camera = FindChild("CameraAnchor") as CameraScript;
		startPos = FindChild("StartPos") as TriggerPosition;
		endPos = FindChild("EndPos") as TriggerPosition;
		uiManager = FindChild("UI") as UI_Manager;

		MapGenerator generator = new MapGenerator();
		
		Array<Node> rope = new Array<Node>();

		for (int i = 0; i < 4; i++)
		{
			Node demoRope = ropePrefab.Instantiate();
			this.AddChild(demoRope);
			rope.Add(demoRope);
			player.TakeRope(demoRope as Rope2D);
		}

		player.TakeWeapon(gun);
		player.TakeWeapon(gun2);

		
		//GD.Print(rope.Count);
		ropeManager = new RopeManager(rope);

		uiManager.Inicialize(this);

		//generate map
		
		

		//to real lenght
		enemySpawnLenght = enemySpawnLenght * 16;

		player.GlobalPosition = tileMap.GetRealPos(new Vector2I(tileMap.playerStart.X, tileMap.playerStart.Y+4));
		
		
		

		Vector2 areaSize = new Vector2(1600, 175);

		startPos.Initialize(player.GlobalPosition, areaSize);
		endPos.Initialize(new Vector2I(tileMap.width / 4 * 1 * 16, tileMap.height / 2 * 16), areaSize);


		camera.status = status;
		enemyList = new List<Enemy>();
		spList = new List<SpawnPoint>();
		switch (status)
		{
			case GameStatus.OnePlayer:
				player.Active = true;
				camera.TeleportCamera(player.GlobalPosition);
				break;
			case GameStatus.Spectator:
				player.Active = false;

				break;
			default:
				break;
		}

		GD.Print(status);



	}


	public override void _Process(double delta)
	{
		if (status != GameStatus.Spectator)
		{
			CheckEnemies();


			closestRope = ropeManager.CheckProximity(player.GlobalPosition, player.distanceToGrapple);
			if(closestRope != null)
			{
				uiManager.showUseLabel = true;
				if(player.use)
				{
					player.SetActiveRope(closestRope);
				}
				
			}
			else
			{
				uiManager.showUseLabel = false;
			}

			if (!startPos.IsPlayerIn())
			{
				//EnemySpawner();
				SpawnFixedEnemies();


			}
		}

		QueueRedraw();
	}

	private void EnemySpawner()
	{
		int orien = rng.RandiRange(-1, 1);
		if (orien == 0) return;
		if (enemyList.Count < maxEnemies)
		{
			Vector2 nPos = tileMap.FindValidPos(new Vector2(player.GlobalPosition.X + enemySpawnLenght, player.GlobalPosition.Y));
			if (nPos != new Vector2(-1, -1))
			{
				GD.Print("Spawner: Spawning Enemy!");
				var instace = ratEnemyPrefab.Instantiate();

				Enemy _enemy = (Enemy)instace;
				AddChild(_enemy);
				_enemy.Position = nPos;
				_enemy.SetActive(player);
				enemyList.Add(_enemy);
			}
		}
	}


	private void SpawnFixedEnemies()
	{
		for (int i = 0; i < tileMap.SpawnPoints.Count; i++)
		{
			SpawnPoint _sp = tileMap.SpawnPoints[i];
			if (_sp.active == false && _sp.Position.DistanceTo(player.GlobalPosition) < enemySpawnLenght
									&& _sp.Position.DistanceTo(player.GlobalPosition) > enemySpawnLenght - 4
									&& enemyList.Count < maxEnemies)
			{
				var instace = skeletonEnemyPrefab.Instantiate();

				GD.Print("Spawner: Spawning Enemy!");
				Enemy _enemy = (Enemy)instace;
				AddChild(_enemy);
				_enemy.Position = _sp.Position;
				_enemy.SetActive(null);

				_sp.active = true;
				tileMap.SpawnPoints[i] = _sp;
				enemyList.Add(_enemy);
			}
		}
	}


	private void CheckEnemies()
	{
		List<Enemy> enemiesToRemove = new List<Enemy>();
		foreach (Enemy _enemy in enemyList)
		{
			if (!_enemy.isAlive || _enemy.GlobalPosition.DistanceTo(player.GlobalPosition) > tileMap.chunkSize.Y * 32)
			{
				enemiesToRemove.Add(_enemy);
			}
		}
		foreach (Enemy e in enemiesToRemove)
		{
			GD.Print("Enemy " + e + " is removed.");

			enemyList.Remove(e);
			e.Delete();
		}
	}




	public Vector2 GetPlayerPosition()
	{
		return player.GlobalPosition;
	}

	public PlayerControler GetPlayerData()
	{
		return player;
	}
	public override void _Draw()
	{
		foreach (SpawnPoint sp in tileMap.SpawnPoints)
		{

			DrawRect(new Rect2(sp.Position, new Vector2(14, 14)), Colors.Red, true);
		}
	}





}
