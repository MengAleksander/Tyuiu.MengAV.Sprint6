using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MengAV.Sprint6.Task2.V11.Lib
{
    public class DataServies : ISprint6Task2V11
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            if (stopValue < startValue)
                throw new ArgumentException("Конечное значение должно быть не меньше начального.");

            double[] values = new double[stopValue - startValue + 1];

            for (int i = 0; i < values.Length; i++)
            {
                int x = startValue + i;
                double denominator = x + 1;

                if (denominator == 0)
                {
                    values[i] = 0;
                }
                else
                {
                    values[i] = Math.Round((Math.Cos(x) / denominator - Math.Cos(x) * 1.3 + 3.0 * x), 2);
                }
            }

            return values;
        }
    }
}
