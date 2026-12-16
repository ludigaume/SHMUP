using Com.IsartDigital.ShmupProto.utils;
using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.JavaScript;
// Author : Eliott richard

namespace Com.IsartDigital.ShmupProto.InGame {
	
	public partial class Enemy : PopCorn
	{
		#region Export
		[Export] Marker2D shootPosition;
		[Export] VisibleOnScreenNotifier2D visibleOnScreen;
        [Export] float TimeInLightToBeKill = 1f;
		#endregion

		#region Private
		private Main main;
        private float shootSpeed = 400f;
		private float shootX = 0f;
		private float shootSpace = 200f;
        private float timeToshoot = 0f;
        private float timeInLight = 0f;
		private float timeBetweenShoot = 2f;
        private bool hasEnterScreen = false;
        private bool isInLight = false;
        protected bool canBeKilled = false;
        private Sprite2D rendererLight;

        #endregion

        #region public

        #endregion


        public override void _Ready()
		{
			base._Ready();
			main = Main.GetInstance();
            rendererLight = (Sprite2D)GetNode("RendererLight");
            visibleOnScreen.ScreenEntered += VisibleOnScreen_ScreenEntered;
			healPoint = 3;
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
        private void VisibleOnScreen_ScreenEntered()
        {
            hasEnterScreen = true;
			GD.Print("Hello");
        }

        public override void _Process(double pDelta)
		{
            float ldelta = (float)pDelta;
			base._Process(ldelta);
			shootX += shootSpeed* ldelta;
			timeToshoot += ldelta;

            

            if (isInLight && !canBeKilled)
            {
                timeInLight += ldelta;
                if(timeInLight > TimeInLightToBeKill)
                {
                    canBeKilled = true;
                    rendererLight.Visible = false;
                }
            }

            if (shootX > shootPosition.GlobalPosition.X + shootSpace &&hasEnterScreen&& timeToshoot>timeBetweenShoot)
			{
				timeToshoot = 0;
				shootX += shootPosition.GlobalPosition.X;
				Shoot lShoot = GD.Load<PackedScene>("res://Scenes/Main/Shoot.tscn").Instantiate() as Shoot;
				lShoot.Position = shootPosition.GlobalPosition;
				lShoot.ShootEnemy = true;
				lShoot.Velocity = Vector2.Left;
                main.GetNode("ShootContainer").AddChild(lShoot);
            }
		}

        public override void EnemyHit()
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
