using System;

public class TPTriangle<T> where T : struct, IConvertible
{

    // Поля для зберігання довжин катетів
    private T catet1;
    private T catet2;

    // Конструктор без параметрів
    public TPTriangle()
    {
        catet1 = (T)Convert.ChangeType(1, typeof(T));
        catet2 = (T)Convert.ChangeType(1, typeof(T));
    }

    // Конструктор з параметрами
    public TPTriangle(T catet1, T catet2)
    {
        if (Convert.ToDouble(catet1) <= 0 || Convert.ToDouble(catet2) <= 0)
            throw new ArgumentException("Catets must be positive numbers.");

        this.catet1 = catet1;
        this.catet2 = catet2;
    }

    // Конструктор копіювання
    public TPTriangle(TPTriangle<T> other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other));

        catet1 = other.catet1;
        catet2 = other.catet2;
    }

    // Введення даних
    public void Input()
    {
        Console.Write("Enter length of catet 1: ");
        catet1 = (T)Convert.ChangeType(Console.ReadLine(), typeof(T));

        Console.Write("Enter length of catet 2: ");
        catet2 = (T)Convert.ChangeType(Console.ReadLine(), typeof(T));
    }

    // Виведення даних
    public void Output()
    {
        Console.WriteLine($"Catet 1: {catet1}");
        Console.WriteLine($"Catet 2: {catet2}");
        Console.WriteLine($"Area: {Area()}");
        Console.WriteLine($"Perimeter: {Perimeter()}");
        Console.WriteLine();
    }

    // Визначення площі
    public double Area()
    {
        return 0.5 * Convert.ToDouble(catet1) * Convert.ToDouble(catet2);
    }

    // Визначення периметру
    public double Perimeter()
    {
        double c1 = Convert.ToDouble(catet1);
        double c2 = Convert.ToDouble(catet2);
        double hypotenuse = Math.Sqrt(c1 * c1 + c2 * c2);
        return c1 + c2 + hypotenuse;
    }

    // Порівняння з іншим трикутником за площею
    public int CompareTo(TPTriangle<T> other)
    {
        return Area().CompareTo(other.Area());
    }

    // Перевантаження оператора +
    public static TPTriangle<T> operator +(TPTriangle<T> t1, TPTriangle<T> t2)
    {
        double c1 = Convert.ToDouble(t1.catet1) + Convert.ToDouble(t2.catet1);
        double c2 = Convert.ToDouble(t1.catet2) + Convert.ToDouble(t2.catet2);
        return new TPTriangle<T>((T)Convert.ChangeType(c1, typeof(T)),
                                 (T)Convert.ChangeType(c2, typeof(T)));
    }

    // Перевантаження оператора -
    public static TPTriangle<T> operator -(TPTriangle<T> t1, TPTriangle<T> t2)
    {
        double c1 = Convert.ToDouble(t1.catet1) - Convert.ToDouble(t2.catet1);
        double c2 = Convert.ToDouble(t1.catet2) - Convert.ToDouble(t2.catet2);

        if (c1 <= 0 || c2 <= 0)
            throw new InvalidOperationException("Resulting catets must be positive.");

        return new TPTriangle<T>((T)Convert.ChangeType(c1, typeof(T)),
                                 (T)Convert.ChangeType(c2, typeof(T)));
    }

    // Перевантаження оператора *
    public static TPTriangle<T> operator *(TPTriangle<T> t, double scalar)
    {
        if (scalar <= 0)
            throw new ArgumentException("Scalar must be positive.");

        double c1 = Convert.ToDouble(t.catet1) * scalar;
        double c2 = Convert.ToDouble(t.catet2) * scalar;

        return new TPTriangle<T>((T)Convert.ChangeType(c1, typeof(T)),
                                 (T)Convert.ChangeType(c2, typeof(T)));
    }
}

class Program
{
    static void Main()
    {
        // Трикутник з int
        TPTriangle<int> t1 = new TPTriangle<int>(3, 4);
        Console.WriteLine("Трикутник t1 (int):");
        t1.Output();

        // Трикутник з double
        TPTriangle<double> t2 = new TPTriangle<double>(5.5, 2.2);
        Console.WriteLine("Трикутник t2 (double):");
        t2.Output();

        // Конструктор копіювання
        TPTriangle<int> t3 = new TPTriangle<int>(t1);
        Console.WriteLine("Трикутник t3 (копія t1):");
        t3.Output();

        // Введення з консолі
        TPTriangle<double> t4 = new TPTriangle<double>();
        Console.WriteLine("Введіть дані для трикутника t4:");
        t4.Input();
        Console.WriteLine("Трикутник t4:");
        t4.Output();

        // Порівняння
        Console.WriteLine("Порівняння t1 і t4 за площею:");
        int cmp = t1.CompareTo(new TPTriangle<int>(2, 6));
        Console.WriteLine(cmp > 0 ? "t1 має більшу площу" :
                          cmp < 0 ? "інший має більшу площу" : "Площі однакові");
        Console.WriteLine();

        // Оператори
        var t5 = t2 + t4;
        Console.WriteLine("Трикутник t5 (t2 + t4):");
        t5.Output();

        var t6 = t2 * 2;
        Console.WriteLine("Трикутник t6 (t2 * 2):");
        t6.Output();

        var t7 = t4 - t2;
        Console.WriteLine("Трикутник t7 (t4 - t2):");
        t7.Output();
    }
}
