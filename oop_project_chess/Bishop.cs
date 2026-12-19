using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project_chess
{
    public class Bishop : Figure
    {
        public Bishop(int x, int y, Color color, FigureType figureType) : base(x, y, color, figureType) { }

        public override bool CanMove(int x, int y, Color color, Figure figure, Figure[,] figures)
        {
            if (Math.Abs(x - X) == Math.Abs(y - Y) && CheckNearFigures(x, y, figure, figures))
            {
                return true;
            }
            return false;
        }
    }
}
