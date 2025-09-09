using System;
using System.IO;

class Program
{
    // Простая хеш-функция
    static uint SimpleHash(byte[] data)
    {
        uint hash = 0;

        foreach (var b in data)
        {
            hash += b;  // добавляем байт к хешу
            hash = (hash << 5) | (hash >> 27);  // сдвигаем хеш для изменения
        }

        return hash;
    }

    // Метод для вычисления хеша файла
    static uint GetFileHash(string filePath)
    {
        byte[] fileData = File.ReadAllBytes(filePath);
        return SimpleHash(fileData);
    }

    static void Main()
    {
        // Массив путей к папкам
        string[] folders = new string[]
        {
            "Source",
            "Change_1bit",
            "Change_1byte",
            "Change_2byte"
        };

        // Цикл по всем папкам
        foreach (var folder in folders)
        {
            // Проверяем, существует ли папка
            if (Directory.Exists(folder))
            {
                Console.WriteLine($"Чтение файлов из папки: {folder}");

                // Получаем все файлы в текущей папке
                string[] files = Directory.GetFiles(folder);

                // Цикл по всем файлам в папке
                foreach (var file in files)
                {
                    uint hash = GetFileHash(file);
                    Console.WriteLine($"Hash для файла {Path.GetFileName(file)}: {hash:X8}");
                }
            }
            else
            {
                Console.WriteLine($"Папка {folder} не найдена!");
            }
        }
    }
}
