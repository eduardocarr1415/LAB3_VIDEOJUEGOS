using System;
using System.Collections.Generic;

namespace CrystalForest
{
    // No Unity, keyboard or networking dependencies. A server can own this state later.
    public sealed class RoundState
    {
        public const int CrystalCount = 6;
        readonly HashSet<int> collected = new HashSet<int>();
        public int Score => collected.Count;
        public int Remaining => CrystalCount - Score;
        public bool Playing { get; private set; }
        public bool Complete => Score == CrystalCount;
        public event Action Changed;
        public void Begin() { collected.Clear(); Playing = true; Changed?.Invoke(); }
        public void Stop() { Playing = false; Changed?.Invoke(); }
        public bool TryCollect(int id)
        {
            if (!Playing || Complete || id < 0 || id >= CrystalCount || !collected.Add(id)) return false;
            if (Complete) Playing = false;
            Changed?.Invoke();
            return true;
        }
    }
}
