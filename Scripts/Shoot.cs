using Godot;
using System;

// Author : Eliott richard

namespace Com.IsartDigital.ShmupProto.InGame {
	
	public partial class Shoot : Area2D
	{        
        private const int Speed = 400;

		private Sprite2D renderer;

		private Vector2 velocity = Vector2.Right;
		private bool shootEnemy = false;
        public override void _Ready()
		{
            AreaEntered += Shoot_AreaEntered;
			renderer = (Sprite2D)GetNode("Renderer");
			renderer.Scale = new Vector2(0.5f, 0.5f);
		}

        private void Shoot_AreaEntered(Area2D area)
        {
            if (area is Enemy lEnemy && !shootEnemy)
			{
                lEnemy.EnemyHit();
				QueueFree();
			}
			else if (area is Shoot lShoot && lShoot.shootEnemy)
			{
				lShoot.QueueFree();
				QueueFree();
			}
			else if (area is Player && shootEnemy)
			{
				GD.Print("PLAYER HIT");
			}
        }

        public override void _Process(double pDelta)
		{
			float lDelta = (float)pDelta;
			Position += velocity * Speed * lDelta;
		}

		public void VelocitySet(Vector2 pVelocity)
		{
			velocity = pVelocity;
		}
		public void ShootEnemySet(bool pShootEnemy)
		{
			shootEnemy = pShootEnemy;
		}


		protected override void Dispose(bool pDisposing)
		{

		}
	}
}
