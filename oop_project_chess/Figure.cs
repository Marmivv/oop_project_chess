using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Xml.Serialization;

namespace oop_project_chess
{
    public class Figure
    {
        public int X { get; protected set; }
        public int Y { get; protected set; }
        public Color BaseColor { get; protected set; }
        public Color Color { get; protected set; }
        public FigureType Type { get; protected set; }

        public Figure(int x, int y, Color color, FigureType type)
        {
            X = x;
            Y = y;
            Color = color;
            BaseColor = color;
            Type = type;
        }

        public void SetColor(Color color)
        {
            Color = color;
        }

        public void Move(int x, int y)
        {
            X = 145 + 80 * x;
            Y = 145 + 80 * y;
        }
    }

    public enum FigureType
    {
        Pawn
    }
}
