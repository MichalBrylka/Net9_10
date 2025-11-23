using System.Text;

namespace Net9_10.Features.CS14;

public sealed class CompoundOps(DemoRunner demo) : Runnable(demo, order: 8, group: "C# 14", description: "08. user-defined compound operators")
{
    public override void Run()
    {
        Section("user-defined compound assignment");

        var a = new Matrix<int>(
        [
            [1, 2, 3],
            [4, 5, 6],
            [7, 8, 9]
        ]
        );
        Dump(a, "a");
        Dump(a.GetHashCode(), "a.GetHashCode()");

        Matrix<int> b = (int[][])
        [
            [-1, -2, -3],
            [-4, 5, -6],
            [-7, -8, -9]
        ];
        Dump(b, "b");


        a += b;
        Dump(a, "a += b");
        Dump(a.GetHashCode(), "a.GetHashCode()");


        Dump(a++, "a++");
        Dump(++a, "++a");
    }
}

public unsafe class Matrix<TNumber> : IAdditionOperators<Matrix<TNumber>, Matrix<TNumber>, Matrix<TNumber>>, IFormattable, IValueWrapper
       where TNumber : unmanaged, INumberBase<TNumber>
{
    private readonly TNumber[,] _data;
    public int Rows { get; }
    public int Columns { get; }
    public int Size { get; }

    object IValueWrapper.Value => _data;

    public TNumber this[int iRow, int iCol] => _data[iRow, iCol];

    #region Ctors
    public Matrix(TNumber[,] data)
    {
        _data = data;
        Rows = data.GetLength(0);
        Columns = data.GetLength(1);
        Size = Rows * Columns;
    }

    public Matrix(TNumber[] data, int columns)
    {
        var data2d = new TNumber[data.Length / columns, columns];

        //Buffer.BlockCopy(data, 0, data2d, 0, data.Length * Unsafe.SizeOf<TNumber>());
        fixed (TNumber* pSource = data, pTarget = data2d)
        {
            for (int i = 0; i < data.Length; i++)
                pTarget[i] = pSource[i];
        }
        _data = data2d;
        Rows = data2d.GetLength(0);
        Columns = data2d.GetLength(1);
        Size = Rows * Columns;
    }

    public Matrix(TNumber[][] data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.Length == 0) throw new ArgumentException("Jagged array must not be empty.", nameof(data));

        int rows = data.Length;
        int cols = data[0].Length;


        for (int i = 1; i < rows; i++)
            if (data[i].Length != cols)
                throw new ArgumentException("All rows in the jagged array must have the same length.", nameof(data));

        _data = new TNumber[rows, cols];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                _data[i, j] = data[i][j];

        Rows = rows;
        Columns = cols;
        Size = rows * cols;
    }
    #endregion

    #region Math

    public unsafe TNumber Sum()
    {
        var result = TNumber.Zero;
        fixed (TNumber* pData = _data)
        {
            var p = pData;
            for (int i = 0; i < Size; i++)
                result += *p++;
        }

        return result;
    }

    public unsafe TResult Sum<TResult>() where TResult : INumber<TResult>
    {
        var result = TResult.Zero;
        fixed (TNumber* pData = _data)
        {
            var p = pData;

            for (int i = 0; i < Size; i++)
                result += TResult.CreateChecked(*p++);
        }

        return result;
    }

    public TResult Average<TResult>() where TResult : INumber<TResult>
    {
        TResult sum = Sum<TResult>();
        return TResult.CreateChecked(sum) / TResult.CreateChecked(Size);
    }
    #endregion

    #region Operators 

    public static implicit operator Matrix<TNumber>(TNumber[][] data) => new(data);

    public static Matrix<TNumber> operator +(Matrix<TNumber> left, Matrix<TNumber> right)
    {
        if (left.Rows != right.Rows || left.Columns != right.Columns) throw new("Sum of 2 matrices is only possible when they are same size");

        var data = new TNumber[left.Rows, left.Columns];

        fixed (TNumber* lSource = left._data, rSource = right._data, target = data)
        {
            for (int i = 0; i < left.Size; i++)
                target[i] = lSource[i] + rSource[i];
        }

        return new Matrix<TNumber>(data);
    }

    public static Matrix<TNumber> operator checked +(Matrix<TNumber> left, Matrix<TNumber> right)
    {
        if (left.Rows != right.Rows || left.Columns != right.Columns) throw new("Sum of 2 matrices is only possible when they are same size");

        var data = new TNumber[left.Rows, left.Columns];

        fixed (TNumber* lSource = left._data, rSource = right._data, target = data)
        {
            for (int i = 0; i < left.Size; i++)
                target[i] = checked(lSource[i] + rSource[i]);
        }

        return new Matrix<TNumber>(data);
    }


    public static Matrix<TNumber> operator ++(Matrix<TNumber> value)
    {
        var data = new TNumber[value.Rows, value.Columns];

        fixed (TNumber* lSource = value._data, target = data)
        {
            for (int i = 0; i < value.Size; i++)
                target[i] = lSource[i]++;
        }

        return new Matrix<TNumber>(data);
    }

    //C# 14 new stuff - no STATIC: +=, -=, *=, /=, %=, &=, |=, ^=, <<=, >>=, >>>=
    public void operator +=(Matrix<TNumber> right)
    {
        if (Rows != right.Rows || Columns != right.Columns) throw new("Sum of 2 matrices is only possible when they are same size");

        fixed (TNumber* lSource = _data, rSource = right._data)
        {
            for (int i = 0; i < Size; i++)
                lSource[i] += rSource[i];
        }
    }

    public void operator ++()
    {
        fixed (TNumber* pData = _data)
        {
            for (int i = 0; i < Size; i++)
                pData[i]++;
        }
    }

    public void operator --()
    {
        fixed (TNumber* pData = _data)
        {
            for (int i = 0; i < Size; i++)
                pData[i]--;
        }
    }

    #endregion

    public override string ToString() => ToString(null, CultureInfo.InvariantCulture);

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var sb = new StringBuilder();
        sb.Append('[');

        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                sb.Append(_data[i, j].ToString(format, formatProvider));
                if (j < Columns - 1)
                    sb.Append(' ');
            }

            if (i < Rows - 1)
                sb.Append("; ");
        }

        sb.Append(']');
        return sb.ToString();
    }
}