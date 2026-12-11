using System;

namespace Sem1Lab06
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            ServerMonitor server = new ServerMonitor();
            global::Monitor monitor = new global::Monitor();

            server.DataReceived += monitor.OnDataReceived;

            Console.WriteLine("Realtime monitor");
            Console.WriteLine("Нажмите Enter для остановки мониторинга.");

            server.Start();

            Console.ReadLine();

            server.Stop();

            Console.WriteLine("Мониторинг остановлен.");
        }
    }
}

public class Monitor
{
    private const int HistorySize = 20;

    private readonly int[] cpuHistory = new int[HistorySize];
    private readonly int[] ramHistory = new int[HistorySize];
    private readonly int[] temperatureHistory = new int[HistorySize];

    // Получение и отображение измерений
    public void OnDataReceived(double cpu, double ram, double temperature)
    {
        int cpuValue = Convert.ToInt32(cpu);
        int ramValue = Convert.ToInt32(ram);
        int temperatureValue = Convert.ToInt32(temperature);

        AddMeasurement(cpuHistory, cpuValue);
        AddMeasurement(ramHistory, ramValue);
        AddMeasurement(temperatureHistory, temperatureValue);

        Console.Clear();

        Console.WriteLine("МОНИТОРИНГ СЕРВЕРА\n");

        Console.WriteLine($"CPU: {cpuValue}%");
        PrintGraph(10, 100, 10, cpuHistory);

        Console.WriteLine("\nRAM: " + ramValue + "%");
        PrintGraph(10, 100, 10, ramHistory);

        Console.WriteLine("\nTemperature: " + temperatureValue + " °C");
        PrintGraph(20, 100, 20, temperatureHistory);

        Console.WriteLine("\nНажмите Enter для остановки мониторинга.");
    }

    // Добавление нового измерения
    private static void AddMeasurement(int[] measurements, int value)
    {
        for (int i = 0; i < measurements.Length - 1; i++)
        {
            measurements[i] = measurements[i + 1];
        }

        measurements[measurements.Length - 1] = value;
    }

    // Отображение вертикального графика
    private static void PrintGraph(int minValue, int maxValue, int step, int[] data)
    {
        int labelWidth = Convert.ToString(maxValue).Length;

        for (int level = maxValue; level >= minValue; level -= step)
        {
            string levelText = Convert.ToString(level);

            Console.Write(new string(' ', labelWidth - levelText.Length));
            Console.Write(levelText + "| ");

            string graphLine = RenderGraph(data, level);

            for (int i = 0; i < graphLine.Length; i++)
            {
                Console.Write(graphLine[i]);
                Console.Write("  ");
            }

            Console.WriteLine();
        }

        Console.WriteLine(
            new string(' ', labelWidth) +
            "+" +
            new string('-', HistorySize * 3 + 1));

        Console.Write(new string(' ', labelWidth + 2));

        for (int i = 1; i <= HistorySize; i++)
        {
            Console.Write(i);

            if (i < 10)
            {
                Console.Write("  ");
            }
            else
            {
                Console.Write(" ");
            }
        }

        Console.WriteLine();
    }

    // Построение строки графика из 20 символов
    public static string RenderGraph(int[] data)
    {
        return RenderGraph(data, 1);
    }

    // Построение строки для заданного порогового значения
    private static string RenderGraph(int[] data, int cap)
    {
        string result = "";

        for (int i = 0; i < HistorySize; i++)
        {
            if (i < data.Length && data[i] >= cap)
            {
                result += "✞";
            }
            else
            {
                result += " ";
            }
        }

        return result;
    }
}