using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project_chess
{
    public class Knight : Figure
    {
        public Knight(int x, int y, Color color, FigureType figureType) : base(x, y, color, figureType) { }

        public override bool CanMove(int x, int y, Color color, Figure figure, Figure[,] figures)
        {
            if ((Math.Abs(x - X) == 2 && Math.Abs(y - Y) == 1) || (Math.Abs(x - X) == 1 && Math.Abs(y - Y) == 2))
            {
                return true;
            }
            return false;
        }
    }
}
