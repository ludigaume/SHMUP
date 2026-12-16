using Godot;
using System;
using Com.IsartDigital.ShmupProto.utils;
using System.Runtime.CompilerServices;
// Author : Eliott richard

namespace Com.IsartDigital.ShmupProto.InGame {
	
	public partial class PopCorn : Enemy
	{
        public override void _Ready()
		{
			visibleOnScreen = GetNode<VisibleOnScreenNotifier2D>("VisibleOnScreen");
            visibleOnScreen.ScreenEntered += VisibleOnScreen_ScreenEntered;
        }

        public override void _Process(double pDelta)
		{
            float lDelta = (float)pDelta;
            Position += Vector2.Left * InitialSpeed * lDelta;
        }

		protected override void Dispose(bool pDisposing)
		{
		}

        public override void EnemyHit()
        {
            if (hasEnterScreen)
            {
                --healPoint;
                if (healPoint == 0)
                {
                    QueueFree();
                }
            }

        }
    }
}
