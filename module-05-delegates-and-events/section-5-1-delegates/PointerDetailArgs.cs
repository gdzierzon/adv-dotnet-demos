using System;

namespace DelegatesDemo
{
    // Classes for Delegate Contravariance (models SG p. 5-14 EventArgs / MouseEventArgs without WinForms)
    class PointerDetailArgs : EventArgs
    {
        public int X { get; }
        public int Y { get; }

        public PointerDetailArgs(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
}
