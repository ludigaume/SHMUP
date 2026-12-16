using Godot;
using System;

// Author : Eliott richard

namespace Com.IsartDigital.ShmupProto.utils {

    public partial class Signal : Node
    {
        static private Signal instance;

        static public Signal GetInstance()
        {
            if (instance == null) instance = new Signal();
            return instance;
        }

        private Signal() : base() { }

        [Signal] public delegate void MainReadyEventHandler();
    }
}
