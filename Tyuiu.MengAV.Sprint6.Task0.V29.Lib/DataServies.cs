using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MengAV.Sprint6.Task0.V29.Lib
{
    public class DataServies : ISprint6Task0V29
    {
        public double Calculate(int x)
        {
            double y = Math.Round((Math.Pow(x, 3) - 1) / (4 * Math.Pow(x, 2)), 3);

            return y;
        }
    }
}
