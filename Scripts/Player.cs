using Com.IsartDigital.ShmupProto.utils;
using Godot;
using System;

// Author : Eliott richard

namespace Com.IsartDigital.ShmupProto.InGame {
	
	public partial class Player : Area2D
	{
		[Export] private float ShootSpace = 100;
        [Export] private float TimeBetweenShoot = 0.25f;
        [Export] private float shootSpeed = 400;
        [Export] private int speed = 250;
        private int levelShoot = 1;
        private float shootX;
		private Vector2 velocity;
        private Main main;
		private bool up,down,left,right,space = false;
		private float time=0;
		private Marker2D markerShoot;
        private static Player instance;

        private Player() : base()
        {
            if (instance != null)
            {
                QueueFree();
                GD.Print(nameof(Player) + " Instance already exists, destroying the last added.");
                return;
            }

            instance = this;
        }

        static public Player GetInstance()
        {
            if (instance == null) instance = (Player)GD.Load<PackedScene>("res://Scenes/Main/Player.tscn").Instantiate();
            return instance;
        }

        public override void _Ready()
		{
			markerShoot = GetNode("Marker2D") as Marker2D;
        }

		public override void _Process(double pDelta)
		{
			float lDelta = (float)pDelta;
			time += lDelta;
			shootX += shootSpeed*lDelta;
			Position += velocity*lDelta*speed;
		}

        public override void _Input(InputEvent @event)
        {
            up = Input.IsActionPressed("Up");
            down = Input.IsActionPressed("Down");
            left = Input.IsActionPressed("Left");
            right = Input.IsActionPressed("Right");
            space = Input.IsActionPressed("Shoot");
            velocity = Vector2.Zero;

            if (up)
            {
                velocity += Vector2.Up;
            }
            if (down)
            {
                velocity += Vector2.Down;
            }
            if (left)
            {
                velocity += Vector2.Left;
            }
            if (right)
            {
                velocity += Vector2.Right;
            }
            if (space && time > TimeBetweenShoot && shootX > markerShoot.GlobalPosition.X + ShootSpace)
            {
                Shoot();
            }
        }
		private void Shoot()
		{
            shootX = markerShoot.GlobalPosition.X;
            time = 0;
            CreateShoot(markerShoot.Position);
        }

        private void CreateShoot(Vector2 pPosition)
        {
            Shoot lShoot = GD.Load<PackedScene>("res://Scenes/Main/Shoot.tscn").Instantiate() as Shoot;
            lShoot.Position = pPosition;
            GetParent().GetNode("ShootContainer").AddChild(lShoot);
        }

		protected override void Dispose(bool pDisposing)
		{

		}
	}
}
