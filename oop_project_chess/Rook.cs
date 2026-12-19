using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project_chess
{
    public class Rook : Figure
    {
        public Rook(int x, int y, Color color, FigureType figureType) : base(x, y, color, figureType) { }

        public override bool CanMove(int x, int y, Color color, Figure figure, Figure[,] figures)
        {
            if ((x - X == 0 || y - Y == 0) && CheckNearFigures(x, y, figure, figures))
            {
                return true;
            }
            return false;
        }

    }
}
