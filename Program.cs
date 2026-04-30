using System;
using System.Collections.Generic;
using System.Linq;

public class Temperature
{
    public double Value { get; set; }
    public string Scale { get; set; } // "C", "F", "K"

    public Temperature(double value, string scale)
    {
        Value = value;
        Scale = scale;
    }

    public double ToCelsius()
    {
        return Scale switch
        {
            "C" => Value,
            "F" => (Value - 32) * 5 / 9,
            "K" => Value - 273.15,
            _ => throw new Exception("Unknown scale")
        };
    }

    public static Temperature FromCelsius(double celsius, string targetScale)
    {
        return targetScale switch
        {
            "C" => new Temperature(celsius, "C"),
            "F" => new Temperature(celsius * 9 / 5 + 32, "F"),
            "K" => new Temperature(celsius + 273.15, "K"),
            _ => throw new Exception("Unknown scale")
        };
    }

    public static Temperature operator +(Temperature a, Temperature b)
    {
        double c1 = a.ToCelsius();
        double c2 = b.ToCelsius();
        return FromCelsius(c1 + c2, a.Scale);
    }

    public static bool operator ==(Temperature a, Temperature b)
    {
        return Math.Abs(a.ToCelsius() - b.ToCelsius()) < 0.0001;
    }

    public static bool operator !=(Temperature a, Temperature b) => !(a == b);

    public override bool Equals(object obj)
    {
        return obj is Temperature t && this == t;
    }

    public override int GetHashCode()
    {
        return ToCelsius().GetHashCode();
    }
}

public class ShoppingCart
{
    public List<string> Items { get; set; } = new List<string>();

    public static ShoppingCart operator +(ShoppingCart cart, string item)
    {
        cart.Items.Add(item);
        return cart;
    }

    public static ShoppingCart operator -(ShoppingCart cart, string item)
    {
        cart.Items.Remove(item);
        return cart;
    }

    public static bool operator ==(ShoppingCart a, ShoppingCart b)
    {
        return a.Items.OrderBy(x => x)
            .SequenceEqual(b.Items.OrderBy(x => x));
    }

    public static bool operator !=(ShoppingCart a, ShoppingCart b) => !(a == b);

    public static bool operator >(ShoppingCart a, ShoppingCart b)
    {
        return a.Items.Count > b.Items.Count;
    }

    public static bool operator <(ShoppingCart a, ShoppingCart b)
    {
        return a.Items.Count < b.Items.Count;
    }

    public override bool Equals(object obj)
    {
        return obj is ShoppingCart cart && this == cart;
    }

    public override int GetHashCode()
    {
        return Items.Count;
    }
}

public class TimeRange
{
    public int Start { get; set; }
    public int End { get; set; }

    public TimeRange(int start, int end)
    {
        Start = start;
        End = end;
    }

    public int Duration => End - Start;

    public static TimeRange operator +(TimeRange a, TimeRange b)
    {
        if (a.End < b.Start || b.End < a.Start)
        {
            throw new Exception("Ranges do not overlap");
        }

        return new TimeRange(
            Math.Min(a.Start, b.Start),
            Math.Max(a.End, b.End)
        );
    }

    public static bool operator ==(TimeRange a, TimeRange b)
    {
        return a.Start == b.Start && a.End == b.End;
    }

    public static bool operator !=(TimeRange a, TimeRange b) => !(a == b);

    public static bool operator >(TimeRange a, TimeRange b)
    {
        return a.Duration > b.Duration;
    }

    public static bool operator <(TimeRange a, TimeRange b)
    {
        return a.Duration < b.Duration;
    }

    public override bool Equals(object obj)
    {
        return obj is TimeRange t && this == t;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Start, End);
    }
}

public class FileSize
{
    public long Size { get; set; }
    public string Unit { get; set; } // KB, MB, GB

    public FileSize(long size, string unit)
    {
        Size = size;
        Unit = unit;
    }

    public double ToBytes()
    {
        return Unit switch
        {
            "KB" => Size * 1024,
            "MB" => Size * 1024 * 1024,
            "GB" => Size * 1024 * 1024 * 1024,
            _ => throw new Exception("Unknown unit")
        };
    }

    public static FileSize FromBytes(double bytes)
    {
        if (bytes >= 1024L * 1024 * 1024)
            return new FileSize((long)(bytes / (1024 * 1024 * 1024)), "GB");

        if (bytes >= 1024L * 1024)
            return new FileSize((long)(bytes / (1024 * 1024)), "MB");

        return new FileSize((long)(bytes / 1024), "KB");
    }

    public static FileSize operator +(FileSize a, FileSize b)
    {
        return FromBytes(a.ToBytes() + b.ToBytes());
    }

    public static bool operator >(FileSize a, FileSize b)
    {
        return a.ToBytes() > b.ToBytes();
    }

    public static bool operator <(FileSize a, FileSize b)
    {
        return a.ToBytes() < b.ToBytes();
    }

    public override string ToString()
    {
        return $"{Size} {Unit}";
    }
}

public class Permission
{
    public bool Read { get; set; }
    public bool Write { get; set; }
    public bool Execute { get; set; }

    public static Permission operator +(Permission a, Permission b)
    {
        return new Permission
        {
            Read = a.Read || b.Read,
            Write = a.Write || b.Write,
            Execute = a.Execute || b.Execute
        };
    }

    public static Permission operator -(Permission a, Permission b)
    {
        return new Permission
        {
            Read = a.Read && !b.Read,
            Write = a.Write && !b.Write,
            Execute = a.Execute && !b.Execute
        };
    }

    public static bool operator ==(Permission a, Permission b)
    {
        return a.Read == b.Read &&
               a.Write == b.Write &&
               a.Execute == b.Execute;
    }

    public static bool operator !=(Permission a, Permission b) => !(a == b);

    public static bool operator true(Permission p)
    {
        return p.Read || p.Write || p.Execute;
    }

    public static bool operator false(Permission p)
    {
        return !(p.Read || p.Write || p.Execute);
    }

    public override bool Equals(object obj)
    {
        return obj is Permission p && this == p;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Read, Write, Execute);
    }
}