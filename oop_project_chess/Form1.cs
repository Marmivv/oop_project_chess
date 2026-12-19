using System.Configuration;
using System.Runtime.CompilerServices;

namespace oop_project_chess
{
    public partial class Form1 : Form
    {
        private Figure[,] figures = new Figure[8,8];
        private Figure selectedFigure;
        public Form1()
        {
            InitializeComponent();
            this.ClientSize = new Size(900, 900);
            CreateFigures();
            
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            int cellSize = 80;
            int offsetX = (this.ClientSize.Width - 640) / 2;
            int offsetY = (this.ClientSize.Height - 640) / 2;
            Brush color = new SolidBrush(Color.White);

            var graphics = e.Graphics;

            DrawCells(cellSize, offsetX, offsetY, graphics);
            DrawFigures(cellSize, graphics);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            var cell = GetCell(e.Location);
            if (cell == null)
            {
                return;
            }

            var (row, column) = cell.Value;
            var figure = figures[row, column];

            if (selectedFigure != null)
            {
                figures[(selectedFigure.Y - 145) / 80, (selectedFigure.X - 145) / 80] = null;
                selectedFigure.Move(column, row);
                figures[row, column] = selectedFigure;
                selectedFigure.SetColor(selectedFigure.BaseColor);
                selectedFigure = null;
                Invalidate();
                return;
            }

            if (figure == null)
            {
                selectedFigure = null;
                return;
            }
            
            selectedFigure = figure;
            figure.SetColor(Color.DarkGray);
            Invalidate();
        }

        private void CreateFigures()
        {
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    figures[i, j] = new Figure(145 + 80 * j, 145 + 80 * i, Color.Aqua, FigureType.Pawn);
                }
            }
            for (int i = 6; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    figures[i, j] = new Figure(145 + 80 * j, 145 + 80 * i, Color.Brown, FigureType.Pawn);
                }
            }
        }

        private void DrawCells(int cellSize, int offsetX, int offsetY, Graphics graphics)
        {
            Brush color = new SolidBrush(Color.White);
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    var cell = new Rectangle(offsetX + cellSize * i, offsetY + cellSize * j, cellSize, cellSize);
                    if ((i + j) % 2 == 0)
                    {
                        color = new SolidBrush(Color.White);
                    }
                    else
                    {
                        color = new SolidBrush(Color.Black);
                    }
                    graphics.FillRectangle(color, cell);
                }
            }
        }

        private void DrawFigures(int cellSize, Graphics graphics)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (figures[i, j] == null)
                    {
                        continue;
                    }
                    var drawingFigure = new Rectangle(figures[i, j].X, figures[i, j].Y, cellSize - 30, cellSize - 30);
                    graphics.FillRectangle(new SolidBrush(figures[i, j].Color), drawingFigure);
                }
            }
        }

        private (int row, int column)? GetCell(Point mousePosition)
        {
            int cellSize = 80;
            int offsetX = (this.ClientSize.Width - 640) / 2;
            int offsetY = (this.ClientSize.Height - 640) / 2;

            int column = (mousePosition.X  - offsetX) / cellSize;
            int row = (mousePosition.Y  - offsetY) / cellSize;

            if (row < 0 || row >= 8 || column < 0 || column >= 8)
            {
                return null;
            }
            return (row, column);
        }
    }
}
