using System;
using System.Collections.Generic;

// Собственное исключение для неверных координат
class InvalidCoordinateException : ArgumentException
{
    public int ErrorCode { get; }

    public InvalidCoordinateException(string message, int errorCode)
        : base(message)
    {
        ErrorCode = errorCode;
    }
}

// Интерфейс для вывода информации
interface IDisplayable
{
    void DisplayInfo();
}

// Абстрактный класс: любое плавучее средство
abstract class WaterCraft : IDisplayable
{
    public string RegNumber { get; set; }

    public WaterCraft(string regNumber)
    {
        RegNumber = regNumber;
    }

    // Абстрактный метод – должен быть реализован в наследниках
    public abstract void Move();

    // Виртуальный метод – можно переопределить
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Плавсредство № {RegNumber}");
    }
}

// Класс координат (задание 1.11)
class Koord
{
    private int degrees;      // градусы
    private float minutes;    // минуты
    private char direction;   // направление (N, S, W, E)

    public int Degrees
    {
        get => degrees;
        set
        {
            if (value < 0)
                throw new InvalidCoordinateException("Градусы не могут быть отрицательными.", 3);
            degrees = value;
        }
    }

    public float Minutes
    {
        get => minutes;
        set
        {
            if (value < 0 || value >= 60)
                throw new InvalidCoordinateException("Минуты должны быть от 0 до 59.999...", 4);
            minutes = value;
        }
    }

    public char Direction
    {
        get => direction;
        set
        {
            char upper = char.ToUpper(value);
            if (upper != 'N' && upper != 'S' && upper != 'W' && upper != 'E')
                throw new InvalidCoordinateException(
                    "Направление должно быть N, S, W или E.", 5);
            direction = upper;
        }
    }

    // Конструкторы
    public Koord() { }

    public Koord(int deg, float min, char dir)
    {
        Degrees = deg;
        Minutes = min;
        Direction = dir;
    }

    // Ввод с клавиатуры с защитой от ошибок
    public void InputFromConsole(bool isLatitude)
    {
        string coordType = isLatitude ? "широты" : "долготы";
        int maxDegrees = isLatitude ? 90 : 180;
        string allowedDirs = isLatitude ? "N или S" : "E или W";

        // Ввод градусов
        while (true)
        {
            try
            {
                Console.Write($"Введите градусы {coordType} (0–{maxDegrees}): ");
                int deg = Convert.ToInt32(Console.ReadLine());
                if (deg < 0)
                    throw new InvalidCoordinateException("Градусы не могут быть отрицательными.", 3);
                if (deg > maxDegrees)
                    throw new InvalidCoordinateException(
                        $"Градусы {coordType} должны быть от 0 до {maxDegrees}.", 8);
                Degrees = deg;
                break;
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите целое число.");
            }
            catch (InvalidCoordinateException ex)
            {
                Console.WriteLine($"Ошибка ({ex.ErrorCode}): {ex.Message}");
            }
        }

        // Ввод минут
        while (true)
        {
            try
            {
                Console.Write($"Введите минуты {coordType} (0–59): ");
                float min = (float)Convert.ToDouble(Console.ReadLine());
                if (min < 0 || min >= 60)
                    throw new InvalidCoordinateException("Минуты должны быть от 0 до 59.999...", 4);
                Minutes = min;
                break;
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите число.");
            }
            catch (InvalidCoordinateException ex)
            {
                Console.WriteLine($"Ошибка ({ex.ErrorCode}): {ex.Message}");
            }
        }

        // Ввод направления
        while (true)
        {
            try
            {
                Console.Write($"Введите направление ({allowedDirs}): ");
                string input = Console.ReadLine();
                if (string.IsNullOrEmpty(input) || input.Length != 1)
                    throw new FormatException();
                char dir = char.ToUpper(input[0]);
                if (isLatitude && dir != 'N' && dir != 'S')
                    throw new InvalidCoordinateException("Для широты допустимы только N или S.", 6);
                if (!isLatitude && dir != 'E' && dir != 'W')
                    throw new InvalidCoordinateException("Для долготы допустимы только E или W.", 7);
                if (dir != 'N' && dir != 'S' && dir != 'W' && dir != 'E')
                    throw new InvalidCoordinateException("Направление должно быть N, S, W или E.", 5);
                Direction = dir;
                break;
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите ровно один символ.");
            }
            catch (InvalidCoordinateException ex)
            {
                Console.WriteLine($"Ошибка ({ex.ErrorCode}): {ex.Message}");
            }
        }
    }

    // Перевод в десятичные градусы (со знаком)
    public double ToDecimalDegrees()
    {
        double value = degrees + minutes / 60.0;
        return (direction == 'S' || direction == 'W') ? -value : value;
    }

    // Вывод с указанием полушария
    public void DisplayWithHemisphere()
    {
        string hemi = direction switch
        {
            'N' => "северной широты",
            'S' => "южной широты",
            'E' => "восточной долготы",
            'W' => "западной долготы",
            _ => ""
        };
        Console.Write($"{degrees}° {minutes:F1}' {hemi}");
    }

    // Статический метод: расстояние между двумя точками
    public static double Distance(Koord lat1, Koord lon1, Koord lat2, Koord lon2)
    {
        double lat1Dec = lat1.ToDecimalDegrees();
        double lon1Dec = lon1.ToDecimalDegrees();
        double lat2Dec = lat2.ToDecimalDegrees();
        double lon2Dec = lon2.ToDecimalDegrees();

        double dLat = lat2Dec - lat1Dec;
        double dLon = lon2Dec - lon1Dec;

        double avgLat = (lat1Dec + lat2Dec) / 2.0;
        double avgLatRad = avgLat * Math.PI / 180.0;

        // 1° широты = 111 км, 1° долготы = 111 км * cos(широты)
        double distLat = Math.Abs(dLat) * 111.0;
        double distLon = Math.Abs(dLon) * 111.0 * Math.Cos(avgLatRad);

        return Math.Sqrt(distLat * distLat + distLon * distLon);
    }

    public override string ToString()
    {
        return $"{degrees}° {minutes:F1}' {direction}";
    }
}

// Класс Ship
class Ship : WaterCraft
{
    private Koord latitude;   // широта
    private Koord longitude;  // долгота

    public Koord Latitude
    {
        get => latitude;
        set => latitude = value ?? throw new ArgumentNullException(nameof(value));
    }

    public Koord Longitude
    {
        get => longitude;
        set => longitude = value ?? throw new ArgumentNullException(nameof(value));
    }

    // Конструктор
    public Ship(string regNumber, Koord lat, Koord lon) : base(regNumber)
    {
        Latitude = lat;
        Longitude = lon;
        Console.WriteLine($"Корабль {RegNumber} построен.");
    }

    // Деструктор
    ~Ship()
    {
        Console.WriteLine($"Корабль {RegNumber} списан (деструктор).");
    }

    // Реализация абстрактного метода
    public override void Move()
    {
        Console.WriteLine($"Корабль {RegNumber} плывёт...");
    }

    // Переопределение виртуального метода
    public override void DisplayInfo()
    {
        Console.Write($"Корабль № {RegNumber}. Координаты: ");
        Console.Write("широта ");
        Latitude.DisplayWithHemisphere();
        Console.Write(", долгота ");
        Longitude.DisplayWithHemisphere();
        Console.WriteLine();
    }

    // Ввод данных корабля с клавиатуры
    public void InputData()
    {
        Console.WriteLine($"\nВвод данных для корабля {RegNumber}:");
        Console.WriteLine("Широта:");
        Latitude.InputFromConsole(true);   // широта – только N/S
        Console.WriteLine("Долгота:");
        Longitude.InputFromConsole(false); // долгота – только E/W
    }

    // Расстояние до другого корабля
    public double DistanceTo(Ship other)
    {
        return Koord.Distance(this.Latitude, this.Longitude,
                              other.Latitude, other.Longitude);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Система учёта кораблей\n");
        List<Ship> fleet = new List<Ship>();

        try
        {
            Console.Write("Введите количество кораблей: ");
            int count = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.Write($"\nКорабль {i + 1}. Введите учётный номер: ");
                string regNum = Console.ReadLine();

                // Создаём корабль с пустыми координатами
                Ship ship = new Ship(regNum, new Koord(), new Koord());
                ship.InputData();
                fleet.Add(ship);
            }

            // Вывод всех кораблей через интерфейс IDisplayable
            Console.WriteLine("\nСписок кораблей");
            for (int i = 0; i < fleet.Count; i++)
            {
                IDisplayable d = fleet[i];
                d.DisplayInfo();
            }

            // Расстояние между первыми двумя кораблями (если их >= 2)
            if (fleet.Count >= 2)
            {
                double dist = fleet[0].DistanceTo(fleet[1]);
                Console.WriteLine($"\nРасстояние между {fleet[0].RegNumber} и {fleet[1].RegNumber}: {dist:F2} км");
            }
            else
            {
                Console.WriteLine("\nНедостаточно кораблей для расчёта расстояния.");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: при вводе количества кораблей ожидалось целое число.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Непредвиденная ошибка: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nПрограмма завершена (finally).");

            // Деструкторы
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Console.ReadKey();
        }
    }
}