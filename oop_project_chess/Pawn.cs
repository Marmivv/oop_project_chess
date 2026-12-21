using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project_chess
{
    public class Pawn : Figure
    {
        public Pawn(int x, int y, Color color, FigureType figureType) : base(x, y, color, figureType) { }

        public override bool CanMove(int x, int y, Color color, Figure figure, Figure[,] figures)
        {
            if (CheckNearFigures(x, y, figure, figures))
            {
                if (color == Color.Aqua)
                {
                    if (x - X == 0 && y - Y == 1)
                    {
                        return true;
                    }
                }
                else
                {
                    if (x - X == 0 && Y - y == 1)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

    }
}
