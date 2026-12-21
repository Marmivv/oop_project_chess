using System;
using System.Collections.Generic;
using System.Text;

namespace oop_project_chess
{
    public class King : Figure
    {
        public Color CheckColor { get; private set; }

        public King(int x, int y, Color color, FigureType figureType) : base(x, y, color, figureType)
        {
            Form1.Check += Form1_Check;
            CheckColor = color;
        }

        private void Form1_Check(Figure figure, Figure[,] figures)
        {
            for (int i = 0; i < figures.GetLength(0); i++)
            {
                for (int j = 0; j < figures.GetLength(1); j++)
                {
                    if (figures[i, j] == null)
                    {
                        continue;
                    }
                    if (figures[i, j].CanMove(X, Y, figure.BaseColor, figure, figures) && figures[i, j].BaseColor != BaseColor)
                    {
                        Color = Color.Yellow;
                        CheckColor = Color;
                        return;
                    }
                }
            }
            Color = BaseColor;
            CheckColor = Color;
        }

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

        public void Unsubscribe()
        {
            Form1.Check -= Form1_Check;
        }

        public Color GetCheckColor()
        {
            return CheckColor;
        }
    }
}
