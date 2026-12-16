using Com.IsartDigital.ShmupProto.utils;
using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.JavaScript;
// Author : Eliott richard

namespace Com.IsartDigital.ShmupProto.InGame {
	
	public partial class Enemy : Area2D
    {
		
        [Export] private float timeInLightToBeKill = 1f;
		private Main main;
        private float shootSpeed = 400f;
		private float shootX = 0f;
		private float shootSpace = 200f;
        private float timeToshoot = 0f;
        private float timeInLight = 0f;
        private float timeBetweenShoot = 2f;
        private bool isInLight = false;
        protected bool canBeKilled = false;
        private Sprite2D rendererLight;
        private Marker2D shootPosition;
        protected const int InitialSpeed = 150;
        protected float speed;
        protected int healPoint = 1;
        protected bool hasEnterScreen = false;
        protected VisibleOnScreenNotifier2D visibleOnScreen;

        public override void _Ready()
		{
			base._Ready();
            visibleOnScreen = GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreen");
            visibleOnScreen.ScreenEntered += VisibleOnScreen_ScreenEntered;
            main = Main.GetInstance();
            rendererLight = (Sprite2D)GetNode("RendererLight");
			healPoint = 3;
            shootPosition = GetNode<Marker2D>("Marker2D");
			shootX = shootPosition.GlobalPosition.X;
            AreaEntered += Enemy_AreaEntered;
            AreaExited += Enemy_AreaExited;
        }
        protected void Enemy_AreaExited(Area2D area)
        {
            if (area is Spotlight lSpotlight)
            {
                isInLight = false;
            }
        }

        protected void Enemy_AreaEntered(Area2D area)
        {
            if (area is Spotlight lSpotlight)
            {
                isInLight = true;
            }
        }
        protected void VisibleOnScreen_ScreenEntered()
        {
            hasEnterScreen = true;
        }

        public override void _Process(double pDelta)
		{
            float lDelta = (float)pDelta;
			base._Process(lDelta);
            Position += Vector2.Left * InitialSpeed * lDelta;
            shootX += shootSpeed* lDelta;
			timeToshoot += lDelta;

            Shoot(lDelta);
		}

        private void Shoot( float pDelta)
        {
            if (isInLight && !canBeKilled)
            {
                timeInLight += pDelta;
                if (timeInLight > timeInLightToBeKill)
                {
                    canBeKilled = true;
                    rendererLight.Visible = false;
                }
            }

            if (shootX > shootPosition.GlobalPosition.X + shootSpace && hasEnterScreen && timeToshoot > timeBetweenShoot)
            {
                timeToshoot = 0;
                shootX += shootPosition.GlobalPosition.X;
                CreateShoot();
            }
        }
        private void CreateShoot()
        {
            Shoot lShoot = GD.Load<PackedScene>("res://Scenes/Main/Shoot.tscn").Instantiate() as Shoot;
            lShoot.Position = shootPosition.GlobalPosition;
            lShoot.VelocitySet(Vector2.Left);
            lShoot.ShootEnemySet(true);
            main.GetNode("ShootContainer").AddChild(lShoot);
        }

        public virtual void EnemyHit()
        {
            if (canBeKilled)
            {
                --healPoint;
            }
            if (healPoint == 0)
            {
                QueueFree();
            }
        }

		protected override void Dispose(bool pDisposing)
		{

		}
    }
}
