using Godot;
using System;

// Author : Eliott richard

namespace Com.IsartDigital.ShmupProto.InGame {
	
	public partial class Spotlight : Area2D
	{

        private Vector2 screenSize;
        private float velocity;
        private int speed = 50;
        private float rotationToPlayer;

        public override void _Ready()
		{
            screenSize = GetViewportRect().Size;
            velocity = 1;
		}

		public override void _Process(double pDelta)
		{
			float lDelta = (float)pDelta;
            VerifyMovement();
            Position = new Vector2(Position.X, Position.Y+velocity*lDelta*speed);
            rotationToPlayer = Mathf.Atan2(Player.GetInstance().Position.Y-Position.Y, Player.GetInstance().Position.X-Position.X );
            GlobalRotation = rotationToPlayer;
		}

        private void VerifyMovement()
        {
            if( Position.Y < 5)
            {
                velocity = -velocity;
            }
            else if ( Position.Y > screenSize.Y - 5)
            {
                velocity = -velocity;
            }
        }

		protected override void Dispose(bool pDisposing)
		{

		}
	}
}
