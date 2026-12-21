using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project_chess
{
    public class Queen : Figure
    {
        public Queen(int x, int y, Color color, FigureType figureType) : base(x, y, color, figureType) { }

        public override bool CanMove(int x, int y, Color color, Figure figure, Figure[,] figures)
        {
            if (((Math.Abs(x - X) == Math.Abs(y - Y)) || (x - X == 0 || y - Y == 0)) && CheckNearFigures(x, y, figure, figures))
            {
                return true;
            }
            return false;
        }
    }
}
