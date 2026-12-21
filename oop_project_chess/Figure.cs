using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Xml.Serialization;

namespace oop_project_chess
{
    public abstract class Figure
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
            X = x;
            Y = y;
        }

        public abstract bool CanMove(int x, int y, Color color, Figure figure, Figure[,] figures);

        public bool CheckNearFigures(int x, int y, Figure figure, Figure[,] figures)
        {
            int rowDirection = Math.Sign(y - Y);
            int columnDirection = Math.Sign(x - X);

            int currentRow = Y + rowDirection;
            int currentColumn = X + columnDirection;


            while (currentRow != y || currentColumn != x)
            {
                if (currentRow >= 8  || currentColumn >= 8 || currentRow <= -1 || currentColumn <= -1)
                {
                    return false;
                }
                if (figures[currentRow, currentColumn] != null)
                {
                    return false;
                }

                currentRow += rowDirection;
                currentColumn += columnDirection;
            }

            return true;
        }
    }

    public enum FigureType
    {
        Pawn,
        Knight,
        Bishop,
        Rook,
        Queen,
        King
    }
}
