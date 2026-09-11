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

        public ConsoleColor Color { get; private set; }
        public ConsoleColor BackgroundColor { get; private set; }

        public InterfaceTile(
            int x,
            int y,
            char symbol,
            ConsoleColor foregroundColor,
            ConsoleColor backgroundColor = ConsoleColor.Black)
        {
            X = x;
            Y = y;
            Symbol = symbol;
            Color = foregroundColor;
            BackgroundColor = backgroundColor;
        }
    }
}
