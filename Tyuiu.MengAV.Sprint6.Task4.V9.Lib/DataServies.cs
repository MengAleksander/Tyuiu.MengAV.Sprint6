using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MengAV.Sprint6.Task4.V9.Lib
{
    public class DataServies : ISprint6Task4V9
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            if (stopValue < startValue)
                throw new ArgumentException("Конечное значение должно быть не меньше начального.");

            double[] values = new double[stopValue - startValue + 1];

            for (int i = 0; i < values.Length; i++)
            {
                int x = startValue + i;
                double denominator = Math.Cos(x) - 2.0 * x;

                if (Math.Abs(denominator) < 1e-12)
                {
                    values[i] = 0;
                }
                else
                {
                    values[i] = Math.Round(((2.0 * x - 3) / denominator + 5.0 * x - Math.Sin(x)), 2);
                }
            }

            return values;
        }
    }
}
