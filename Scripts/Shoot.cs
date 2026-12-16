using Godot;
using System;

// Author : Eliott richard

namespace Com.IsartDigital.ShmupProto.InGame {
	
	public partial class Shoot : Area2D
	{        
		#region Private
        private const int Speed = 400;

		private Sprite2D Renderer;
		#endregion

		#region Public
		public Vector2 Velocity = Vector2.Right;
		public bool ShootEnemy = false;
        #endregion
        public override void _Ready()
		{
            AreaEntered += Shoot_AreaEntered;
			Renderer = (Sprite2D)GetNode("Renderer");
			Renderer.Scale = new Vector2(0.5f, 0.5f);
		}

        private void Shoot_AreaEntered(Area2D area)
        {
            if (area is PopCorn lPopCorn && !ShootEnemy)
			{
                lPopCorn.EnemyHit();
				QueueFree();
			}
			else if (area is Player && ShootEnemy)
			{
				GD.Print("PLAYER HIT");
			}
        }

        public override void _Process(double pDelta)
		{
			float lDelta = (float)pDelta;
			Position += Velocity * Speed * lDelta;
		}

		protected override void Dispose(bool pDisposing)
		{

		}
	}
}
