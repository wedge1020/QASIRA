using System;
using System.Collections.Generic;
using Vircon32;
using static Qasira.Lang;

namespace Qasira
{
    /// An open gate sorts at the bottom of its posts, like an actor at that depth.
    public sealed class RaisedGate : Actor
    {
        public int Tint;

        public RaisedGate(int x, int y)
        {
            X = x * 32;
            Y = y * 32 + 62;
        }

        public bool At(int x, int y) => X == x * 32 && Y == y * 32 + 62;

        public bool OnScreen(int camX, int camY) =>
            X + 32 > camX && X < camX + 640 && Y + 2 > camY && Y - 62 < camY + 360;

        public override void Draw(int camX, int camY)
        {
            Video.SelectTexture(TilesTex);
            Video.SelectRegion(Gfx.OpenGate);
            Video.SetMultiplyColor(Tint);
            Video.DrawRegionAt((int)X - camX, (int)Y - camY);
            Video.SetMultiplyColor(Color.White);
        }
    }

    public abstract partial class Area
    {
        public readonly List<RaisedGate> RaisedGates = new List<RaisedGate>();

        protected void RaiseGate(int x, int y)
        {
            Deco[y * W + x] = Deco[(y + 1) * W + x] = -1;
            Open(x, y);
            Open(x, y + 1);
            // A stone can make a gate permanent while a foot is already holding it up.
            foreach (RaisedGate gate in RaisedGates)
                if (gate.At(x, y)) return;
            RaisedGates.Add(new RaisedGate(x, y));
        }

        void LowerGate(int x, int y)
        {
            for (int i = 0; i < RaisedGates.Count; i++)
                if (RaisedGates[i].At(x, y)) {
                    RaisedGates.RemoveAt(i);
                    break;
                }
            Put(T.GATE, x, y, 1, 2, 0, 2);
        }
    }
}
