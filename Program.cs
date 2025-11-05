using System.IO;
namespace program
{
    class Program
    {
        public static void Main()
        {
            Console.WriteLine("inner point");
            createSomeFile();
        }

        static void createSomeFile()
        {
            try
            {
                using (FileStream fs = new FileStream("test.txt", FileMode.CreateNew))
                {
              
                    byte[] data = System.Text.Encoding.UTF8.GetBytes("Содержимое файла");
                    fs.Write(data, 0, data.Length);
                }
                Console.WriteLine("Файл успешно создан");
            }
            catch 
            {
                Console.WriteLine($"Ошибка: Файл уже существует");
            }
        }
    }
}

