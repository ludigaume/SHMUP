using Godot;
using System;
using Com.IsartDigital.ShmupProto.utils;
using System.Runtime.CompilerServices;
// Author : Eliott richard

namespace Com.IsartDigital.ShmupProto.InGame {
	
	public partial class PopCorn : Area2D
	{
        #region Export
		#endregion

		#region Private
		protected const int InitialSpeed = 150;
        protected float speed;
        protected int healPoint = 1;
        #endregion

        #region public

        #endregion


        public override void _Ready()
		{
		}

        public override void _Process(double pDelta)
		{
			float lDelta = (float)pDelta;
			Position += Vector2.Left *InitialSpeed* lDelta;
		}

		protected override void Dispose(bool pDisposing)
		{
		}
        public virtual void EnemyHit()
        {
			--healPoint;
			if(healPoint == 0)
			{
				QueueFree();
			}
        }
    }
}
