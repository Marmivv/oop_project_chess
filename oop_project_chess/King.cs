using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project_chess
{
    public class King : Figure
    {
        public King(int x, int y, Color color, FigureType figureType) : base(x, y, color, figureType) { }

        public override bool CanMove(int x, int y, Color color, Figure figure, Figure[,] figures)
        {
            var lengthX = Math.Abs(x - X);
            var lengthY = Math.Abs(y - Y);
            if ((lengthX == 1 && lengthY == 1) || (lengthX == 1 && lengthY == 0) || (lengthX == 0 && lengthY == 1))
            {
                return true;
            }
            return false;
        }
    }
}
