using Com.IsartDigital.ShmupProto.utils;
using Godot;
using Godot.Collections;
using System.Collections.Generic;

// Author : Eliott richard

namespace Com.IsartDigital.ShmupProto.InGame {

	public partial class Main : Node2D
	{

        private static Main instance;


        private Main() : base()
        {
            if (instance != null)
            {
                QueueFree();
                GD.Print(nameof(Main) + " Instance already exists, destroying the last added.");
                return;
            }

            instance = this;
        }
        static public Main GetInstance()
        {
            if (instance == null) instance = (Main)GD.Load<PackedScene>("res://Scenes/Main/Main.tscn").Instantiate();
            return instance;
        }


        public override void _Ready()
		{

		}

		public override void _Process(double pDelta)
		{
			float lDelta = (float)pDelta;

		}

		protected override void Dispose(bool pDisposing)
		{

		}
	}
}
