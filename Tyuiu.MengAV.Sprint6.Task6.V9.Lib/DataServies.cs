using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MengAV.Sprint6.Task6.V9.Lib
{
    public class DataServies : ISprint6Task6V9
    {
        public string CollectTextFromFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Файл не найден.", path);

            return string.Join(" ", File 
                    .ReadAllLines(path)
                    .Select(line => line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries))
                    .Where(words => words.Length > 0)
                    .Select(words => words[words.Length - 1]));
        }
    }
}
