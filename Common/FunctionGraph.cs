namespace Tyuiu.SobjaninMI.Sprint6.Common;

internal static class FunctionGraph
{
    internal static void Draw(Graphics graphics, Size size, Font font, double[] values)
    {
        if (values.Length < 2)
        {
            graphics.DrawString("Нажмите «Выполнить», чтобы построить график.", font, Brushes.DimGray, 12, 12);
            return;
        }

        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int left = 57;
        int right = size.Width - 19;
        int top = 18;
        int bottom = size.Height - 41;
        double minimum = Math.Min(0, values.Min());
        double maximum = Math.Max(0, values.Max());
        if (minimum == maximum)
        {
            maximum = minimum + 1;
        }

        for (int tick = 0; tick <= 4; tick++)
        {
            int y = top + (bottom - top) * tick / 4;
            double label = Math.Round(maximum - (maximum - minimum) * tick / 4, 1);
            graphics.DrawLine(Pens.Gainsboro, left, y, right, y);
            graphics.DrawString(label == 0 ? "0" : label.ToString("0.#"), font, Brushes.DimGray, 3, y - 7);
        }

        float zero = top + (float)(maximum / (maximum - minimum) * (bottom - top));
        graphics.DrawLine(Pens.Gray, left, zero, right, zero);
        graphics.DrawLine(Pens.Gray, (left + right) / 2, top, (left + right) / 2, bottom);
        graphics.DrawString("X", font, Brushes.DimGray, (left + right) / 2, bottom + 22);

        PointF[] points = new PointF[values.Length];
        for (int i = 0; i < values.Length; i++)
        {
            float x = left + i * (right - left) / (float)(values.Length - 1);
            float y = top + (float)((maximum - values[i]) / (maximum - minimum) * (bottom - top));
            points[i] = new PointF(x, y);
            graphics.DrawLine(Pens.Gainsboro, x, top, x, bottom);
            graphics.DrawString((i - 5).ToString(), font, Brushes.DimGray, x - 5, bottom + 3);
        }

        using Pen line = new Pen(Color.RoyalBlue, 2);
        graphics.DrawLines(line, points);
        foreach (PointF point in points)
        {
            graphics.FillEllipse(Brushes.RoyalBlue, point.X - 3, point.Y - 3, 6, 6);
        }
    }
}
