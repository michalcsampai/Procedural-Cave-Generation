using Godot;
using Godot.Collections;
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
	public bool useRandomSeed;
	[Export]
	public bool debugDraw;
	public PlayerControler player;
	public CameraScript camera;
	public TileMap tileMap;
	public PackedScene ratEnemyPrefab;
	public PackedScene skeletonEnemyPrefab;

	public PackedScene ropePrefab = GD.Load<PackedScene>("res://Scenes/Rope2D.tscn");
	public RandomNumberGenerator rng;
	private List<Enemy> enemyList;
	private TriggerPosition startPos;
	private TriggerPosition endPos;

	private UI_Manager uiManager;
	private RopeManager ropeManager;
	private Rope2D closestRope;
	private Timer deathTimer;

	private CanvasModulate canvasModulate;
	private bool active;

	public override void _Ready()
	{
		rng = new RandomNumberGenerator();
		tileMap = FindChild("TileMap") as TileMap;
		player = FindChild("Player") as PlayerControler;
		camera = FindChild("CameraAnchor") as CameraScript;
		startPos = FindChild("StartPos") as TriggerPosition;
		endPos = FindChild("EndPos") as TriggerPosition;
		uiManager = FindChild("UI") as UI_Manager;
		deathTimer = FindChild("DeathTimer") as Timer;
		canvasModulate = FindChild("CanvasModulate") as CanvasModulate;

		//[Signals]
		SignalBus.Instance.GunIn += uiManager.ShowTakeLabel;
		SignalBus.Instance.GunOut += uiManager.HideTakeLabel;
		SignalBus.Instance.InduceStress += camera.InduceStress;
		SignalBus.Instance.PlayerDeath += EndGame_F;
		deathTimer.Timeout += SceneChangeWrapper;
		uiManager.AnimationSignal += StartGame;


		Array<Node> rope = new Array<Node>();

		for (int i = 0; i < 4; i++)
		{
			Node demoRope = ropePrefab.Instantiate();
			this.AddChild(demoRope);
			rope.Add(demoRope);
			player.TakeRope(demoRope as Rope2D);
		}

		//Gun gun = ItemManager.GetItemByName("gasserRevolver").Instantiate() as Gun;
		//Gun gun = ItemManager.GetItemByName("doubleShotgun").Instantiate() as Gun;
		Gun gun = ItemManager.GetItemByName("ruby").Instantiate() as Gun;

		AddChild(gun);




		ropeManager = new RopeManager(rope);

		uiManager.Inicialize(this);

		//generate map
		if (useRandomSeed) tileMap.seed = rng.RandiRange(1, 10000);
		Vector2 playerStartPos = tileMap.GenerateMap();
		tileMap.GenerateChunks();



		//To real lenght
		//================
		enemySpawnLenght = enemySpawnLenght * 16;

		player.GlobalPosition = playerStartPos;




		Vector2 areaSize = new Vector2(1600, 175);

		startPos.Initialize(player.GlobalPosition, areaSize);
		endPos.Initialize(new Vector2I(tileMap.width / 4 * 1 * 16, tileMap.height / 2 * 16), areaSize);


		camera.status = status;
		enemyList = new List<Enemy>();
		if (status == GameStatus.Spectator) canvasModulate.Visible = false;
		camera.TeleportCamera(player.GlobalPosition);
		GD.Print(status);
		uiManager.PlayAnimation("fade_out");
		player.TakeWeapon(gun);



	}


	public override void _Process(double delta)
	{
		
		if (status != GameStatus.Spectator)
		{

			tileMap.ChunkSystem(player.GlobalPosition);
			if (!active) return;
			tileMap.RevealArea(player.GlobalPosition, player.revealDistance);
			closestRope = ropeManager.CheckProximity(player.GlobalPosition, player.distanceToGrapple);
			if (closestRope != null)
			{
				uiManager.ShowUseLabel(true);
				if (player.use == 2)
				{
					player.SetActiveRope(closestRope);
				}
				else if (player.use == 1)
				{
					player.TakeRope(closestRope);
					closestRope.ClearNodes();
				}
				
			}
			else
			{
				uiManager.ShowUseLabel(false);
			}

			if (endPos.IsPlayerIn())
			{
				EndGame_S();
				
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
			Vector2 nPos = Vector2.Zero;// tileMap.FindValidPos(new Vector2(player.GlobalPosition.X + enemySpawnLenght, player.GlobalPosition.Y));
			if (nPos != new Vector2(-1, -1))
			{
				GD.Print("Spawner: Spawning Enemy!");
				var instace = ratEnemyPrefab.Instantiate();

				Enemy _enemy = (Enemy)instace;
				AddChild(_enemy);
				_enemy.Position = nPos;
				_enemy.SetActive(true);
				enemyList.Add(_enemy);
			}
		}
	}



	private void EndGame_S()
	{
		uiManager.PlayAnimation("fade_in");
		deathTimer.Start();
		active = false;

	}
	public void EndGame_F()
	{
		uiManager.PlayAnimation("fade_in");
		deathTimer.Start();
	}

	public void StartGame()
	{
		switch (status)
		{
			case GameStatus.OnePlayer:
				player.active = true;
				break;
			case GameStatus.Spectator:
				player.active = false;

				break;
			default:
				break;
		}
		camera.active = true;	
		active = true;
	}

	private void SceneChangeWrapper()
	{
		SignalBus.Instance.GunIn -= uiManager.ShowTakeLabel;
		SignalBus.Instance.GunOut -= uiManager.HideTakeLabel;
		SignalBus.Instance.InduceStress -= camera.InduceStress;
		SignalBus.Instance.PlayerDeath -= EndGame_F;
		uiManager.AnimationSignal -= StartGame;

		StageManager.Instance.LoadStage("res://Scenes/Stages/transition_screen.tscn");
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
		
		if(debugDraw)
		{
			for (int x = 0; x < tileMap.width*tileMap.tileSize; x+=tileMap.chunkSize.X*tileMap.tileSize)
				DrawLine(new Vector2(x,0), new Vector2(x,tileMap.height*tileMap.tileSize), Colors.Red, 10.0f);
					
			for (int y = 0; y < tileMap.height*tileMap.tileSize; y+=tileMap.chunkSize.Y*tileMap.tileSize)
				DrawLine(new Vector2(0,y), new Vector2(tileMap.width*tileMap.tileSize,y), Colors.Red, 10.0f);
		
		}
	}


}
