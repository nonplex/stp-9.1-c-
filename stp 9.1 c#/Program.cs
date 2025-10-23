using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization; // по зд: для поддержки кириллицы

// по зд: класс для управления логикой программы
class NumberProcessor
{
    private List<int> numbers; // по зд: поле - контейнер для целых чисел

    public NumberProcessor()
    {
        this.numbers = new List<int>();
    }

    // по зд: метод загрузки чисел из файла
    public bool LoadNumbersFromFile(string filename)
    {
        try
        {
            string[] lines = File.ReadAllLines(filename);
            foreach (string line in lines)
            {
                if (int.TryParse(line.Trim(), out int number))
                {
                    numbers.Add(number);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
            return false; // по зд: защита от ошибок
        }
        return true;
    }

    // по зд: метод вывода содержимого контейнера через итератор
    public void PrintNumbers()
    {
        foreach (int number in numbers)
        {
            Console.Write($"{number} ");
        }
        Console.WriteLine();
    }

    // по зд: метод выполнения сортировки с предикатом (делегатом сравнения)
    public void SortNumbers()
    {
        numbers.Sort((a, b) => {
            // Извлечение цифр для числа a
            int last_a = a % 10;
            int second_a = (a / 10) % 10;
            int first_a = a / 100;

            // Извлечение цифр для числа b
            int last_b = b % 10;
            int second_b = (b / 10) % 10;
            int first_b = b / 100;

            // по зд: сортировка по последней цифре
            if (last_a != last_b)
            {
                return last_a.CompareTo(last_b);
            }
            // по зд: если последние равны, сортировка по второй
            if (second_a != second_b)
            {
                return second_a.CompareTo(second_b);
            }
            // по зд: если последние и вторые равны, сортировка по первой
            return first_a.CompareTo(first_b);
        });
    }

    // по зд: геттер для проверки результата
    public List<int> GetNumbers()
    {
        return numbers;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // по зд: установка русской локализации
        System.Threading.Thread.CurrentThread.CurrentCulture = new CultureInfo("ru-RU");

        NumberProcessor processor = new NumberProcessor(); // по зд: создание экземпляра класса

        // по зд: загрузка чисел из файла
        if (!processor.LoadNumbersFromFile("input.txt"))
        {
            Console.WriteLine("Не удалось загрузить числа из файла.");
            return; // по зд: выход при ошибке
        }

        // по зд: вывод содержимого контейнера до сортировки
        Console.WriteLine("Содержимое контейнера до сортировки:");
        processor.PrintNumbers();

        // по зд: выполнение сортировки
        processor.SortNumbers();

        // по зд: вывод содержимого контейнера после сортировки
        Console.WriteLine("Содержимое контейнера после сортировки:");
        processor.PrintNumbers();
    }
}