using System.Configuration;
using System.Data.Common;
using System.Runtime.CompilerServices;

namespace oop_project_chess
{
    public partial class Form1 : Form
    {
        private Figure[,] figures = new Figure[8,8];
        private Figure selectedFigure;
        private Color currentColorChoice = Color.Aqua;
        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            this.ClientSize = new Size(900, 900);
            CreateFigures();
            
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            label1.Text = $"Текущий ход: {currentColorChoice.Name}";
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
                if (TryMoveFigure(row, column, selectedFigure.BaseColor))
                {
                    MoveFigure(row, column);
                }
                else
                {
                    selectedFigure.SetColor(selectedFigure.BaseColor);
                    selectedFigure = null;
                }
                Invalidate();
                return;
            }

            if (figure == null)
            {
                selectedFigure = null;
                return;
            }
            if (figure.Color == currentColorChoice)
            {
                selectedFigure = figure;
                figure.SetColor(Color.DarkGray);
            }
            Invalidate();
        }

        private void CreateFigures()
        {
            for (int j = 0; j < 8; j++)
            {
                figures[1, j] = new Pawn(j, 1, Color.Aqua, FigureType.Pawn);
                figures[6, j] = new Pawn(j, 6, Color.Brown, FigureType.Pawn);
            }
            
            for (int j = 0; j < 8; j++)
            {
                switch (j)
                {
                    case 0: case 7:
                        figures[0, j] = new Rook(j, 0, Color.Aqua, FigureType.Rook);
                        figures[7, j] = new Rook(j, 7, Color.Brown, FigureType.Rook);
                        break;
                    case 1: case 6:
                        figures[0, j] = new Knight(j, 0, Color.Aqua, FigureType.Knight);
                        figures[7, j] = new Knight(j, 7, Color.Brown, FigureType.Knight);
                        break;
                    case 2: case 5:
                        figures[0, j] = new Bishop(j, 0, Color.Aqua, FigureType.Bishop);
                        figures[7, j] = new Bishop(j, 7, Color.Brown, FigureType.Bishop);
                        break;
                    case 3:
                        figures[0, j] = new Queen(j, 0, Color.Aqua, FigureType.Queen);
                        figures[7, j] = new Queen(j, 7, Color.Brown, FigureType.Queen);
                        break;
                    case 4:
                        figures[0, j] = new King(j, 0, Color.Aqua, FigureType.King);
                        figures[7, j] = new King(j, 7, Color.Brown, FigureType.King);
                        break;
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
                    var drawingFigure = new Rectangle(figures[i, j].X * 80 + 145, figures[i, j].Y * 80 + 145, cellSize - 30, cellSize - 30);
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

        private void MoveFigure(int row, int column)
        {
            figures[selectedFigure.Y, selectedFigure.X] = null;
            selectedFigure.Move(column, row);
            figures[row, column] = selectedFigure;
            selectedFigure.SetColor(selectedFigure.BaseColor);
            if (selectedFigure.Color == Color.Aqua)
            {
                currentColorChoice = Color.Brown;
            }
            else
            {
                currentColorChoice = Color.Aqua;
            }
            selectedFigure = null;

        }

        private bool TryMoveFigure(int row, int column, Color color)
        {
            if (selectedFigure.CanMove(column, row, color, selectedFigure, figures))
            {
                return figures[row, column]?.BaseColor != selectedFigure.BaseColor;
            }
            return false;
        }

    }
}
