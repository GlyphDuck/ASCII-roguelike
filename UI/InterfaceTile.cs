using System;
using System.Collections.Generic;
using System.Text;

namespace ASCII_roguelike.UI
{
    internal class InterfaceTile
    {
        public int X {  get; private set; }
        public int Y {  get; private set; }

        public char Symbol { get; private set; }

        public ConsoleColor ForegroundColor { get; private set; }

        public InterfaceTile(int x, int y, char symbol, ConsoleColor foregroundColor)
        {
            X = x;
            Y = y;
            Symbol = symbol;
            ForegroundColor = foregroundColor;
        }
    }
}
