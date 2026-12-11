using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MengAV.Sprint6.Task1.V3.Lib
{
    public class DataServies : ISprint6Task1V3
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            if (stopValue < startValue)
                throw new ArgumentException(
                    "Конечное значение должно быть не меньше начального.");

            int count = stopValue - startValue + 1;
            double[] values = new double[count];

            for (int i = 0; i < count; i++)
            {
                int x = startValue + i;
                double denominator = 2.0 * x - 0.5;

                if (denominator == 0)
                {
                    values[i] = 0;
                }
                else
                {
                    values[i] = 5 - 3.0 * x
                                + (1 + Math.Sin(x)) / denominator;
                }
            }

            return values;
        }
    }
}
