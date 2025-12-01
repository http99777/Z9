using System;
using System.IO;


class MyArrayList
{
  
    private string[] data;
    
    private int size;

   
    public MyArrayList()
    {
        data = new string[10]; 
        size = 0; 
    }

   
    public void Add(string item)
    {
        
        if (size == data.Length)
        {
           
            string[] newData = new string[data.Length * 2];

            
            for (int i = 0; i < size; i++)
            {
                newData[i] = data[i];
            }

            data = newData;
        }

        
        data[size] = item;
        size++; 
    }

    // Получить элемент по индексу
    public string Get(int index)
    {
        
        if (index >= 0 && index < size)
        {
            return data[index];
        }
       
        return "";
    }

    
    public void RemoveAt(int index)
    {
        
        if (index < 0 || index >= size)
        {
            return; 
        }

        // Сдвигаем все элементы после удаляемого
        for (int i = index; i < size - 1; i++)
        {
            data[i] = data[i + 1];
        }

       
        size--;
    }

    // Количество элементов в массиве
    public int Count()
    {
        return size;
    }
}

class Program
{
    // Функция для очистки тега
    static string CleanTag(string tag)
    {
        // Убираем < и >
        string clean = tag.Substring(1, tag.Length - 2);

        // Убираем / если есть
        if (clean[0] == '/')
        {
            clean = clean.Substring(1);
        }

        // Делаем все буквы маленькими
        clean = clean.ToLower();

        return clean;
    }

    static void Main()
    {
        // Создаём наш массив для тегов
        MyArrayList tags = new MyArrayList();

      
        if (File.Exists("input.txt"))
        {
           
            string[] lines = File.ReadAllLines("input.txt");

            foreach (string line in lines)
            {
                
                string cleanLine = line.Replace(" ", "");

                // Ищем теги в строке
                for (int i = 0; i < cleanLine.Length; i++)
                {
                  
                    if (cleanLine[i] == '<')
                    {
                        
                        int end = cleanLine.IndexOf('>', i);

                        if (end > i)
                        {
                            // Вырезаем тег
                            string tag = cleanLine.Substring(i, end - i + 1);

                            // Проверка, что тег правильный
                            // Тег должен быть минимум 3 символа: <a>
                            // Первый символ после < должен быть буквой или /
                            if (tag.Length >= 3)
                            {
                                char firstChar = tag[1]; // Символ после <

                                // Если первый символ буква или /
                                if ((firstChar >= 'a' && firstChar <= 'z') ||
                                    (firstChar >= 'A' && firstChar <= 'Z') ||
                                    firstChar == '/')
                                {
                                    // Если первый символ /, то второй должен быть буквой
                                    if (firstChar != '/' || tag.Length >= 4)
                                    {
                                        // Добавляем тег в массив
                                        tags.Add(tag);
                                    }
                                }
                            }

                           
                            i = end;
                        }
                    }
                }
            }

            // Удаление овторяющихся теги
            for (int i = 0; i < tags.Count(); i++)
            {
                string cleanI = CleanTag(tags.Get(i));

                
                for (int j = i + 1; j < tags.Count(); j++)
                {
                   
                    string cleanJ = CleanTag(tags.Get(j));

                   
                    if (cleanI == cleanJ)
                    {
                        tags.RemoveAt(j);
                        j--; 
                    }
                }
            }

            Console.WriteLine("Найденные теги:");
            for (int i = 0; i < tags.Count(); i++)
            {
                Console.WriteLine(tags.Get(i));
            }

            using (StreamWriter writer = new StreamWriter("output.txt"))
            {
                for (int i = 0; i < tags.Count(); i++)
                {
                    writer.WriteLine(tags.Get(i));
                }
            }

            Console.WriteLine("\nРезультат сохранён в output.txt");
        }
        else
        {
            Console.WriteLine("Файл input.txt не найден!");

            
            File.WriteAllText("input.txt", "<html><body><h1>Hello</h1></body></html>\n<div>Test</div>\n<hTmL></HTML>");
            Console.WriteLine("Создан пример файла input.txt");
        }
    }
}