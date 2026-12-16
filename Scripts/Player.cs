using Com.IsartDigital.ShmupProto.utils;
using Godot;
using System;

// Author : Eliott richard

namespace Com.IsartDigital.ShmupProto.InGame {
	
	public partial class Player : Area2D
	{
		[Export] float shootSpace = 100;
        float shootSpeed = 400;
        float shootX;
		Vector2 Velocity;
        Main Main;
		int speed = 250;
		bool up,down,left,right,space = false;
		private const float TimeBetweenShoot = 0.25f;
		private float Time=0;
		Marker2D markerShoot;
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
			Time += lDelta;
			Movement();
			shootX += shootSpeed*lDelta;
			Position += Velocity*lDelta*speed;
		}

		private void Movement()
		{
			up = Input.IsActionPressed("Up");
			down = Input.IsActionPressed("Down");
			left = Input.IsActionPressed("Left");
			right = Input.IsActionPressed("Right");
			space = Input.IsActionPressed("Shoot");
			Velocity = Vector2.Zero;

			
			if (up)
			{
				Velocity += Vector2.Up;
			}
			if (down)
			{
				Velocity += Vector2.Down;
			}
			if (left)
			{
				Velocity += Vector2.Left;
			}
			if (right)
			{
				Velocity += Vector2.Right;
			}
			if (space && Time > TimeBetweenShoot&& shootX > markerShoot.GlobalPosition.X+shootSpace)
			{
				shootX = markerShoot.GlobalPosition.X;
				Time = 0;
				Shoot lShoot =GD.Load<PackedScene>("res://Scenes/Main/Shoot.tscn").Instantiate() as Shoot;
				lShoot.Position = markerShoot.GlobalPosition;
				GetParent().GetNode("ShootContainer").AddChild(lShoot);
			}
		}



		protected override void Dispose(bool pDisposing)
		{

		}



	}
}
