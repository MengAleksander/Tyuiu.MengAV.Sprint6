using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MengAV.Sprint6.Task5.V4.Lib
{
    public class DataServies : ISprint6Task5V4
    {
        public double[] LoadFromDataFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Файл не найден.", path);

            return File.ReadAllLines(path)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line =>
                {
                    string normalized = line.Trim().Replace(',', '.');

                    if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                    {
                        throw new FormatException($"Не удалось прочитать значение: {line}");
                    }

                    return value;
                })
                .Where(value => Math.Abs(value - Math.Round(value)) < 1e-9)
                .ToArray();
        }
    }
}
