using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using MathNet.Numerics.Providers.LinearAlgebra;

namespace MathNetHelper;

public static class MklWrapper
{
    /// <summary>
    /// result  = alpha * a * b + beta * result
    /// b and result must be non-overlapping
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void MatrixMultiply(ReadOnlySpan<double> a, int rowsA, int columnsA, ReadOnlySpan<double> b, int rowsB, int columnsB, double alpha, double beta, Span<double> result)
    {
        MatrixMultiply(Transpose.DontTranspose, Transpose.DontTranspose, alpha, a, rowsA, columnsA, b, rowsB, columnsB, beta, result);
    }

    /// <summary>
    /// result  = alpha * a * b + beta * result
    /// b and result must be non-overlapping
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void MatrixMultiply(MathNet.Numerics.LinearAlgebra.Double.DenseMatrix a, ReadOnlySpan<double> b, double alpha, double beta, Span<double> result)
    {
        MatrixMultiply(Transpose.DontTranspose, Transpose.DontTranspose, alpha, a.Values, a.RowCount, a.ColumnCount, b, b.Length, 1, beta, result);
    }

    /// <summary>
    /// result = alpha * a * b + beta * result
    /// b and result must be non-overlapping
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void MatrixMultiply(MathNet.Numerics.LinearAlgebra.Double.DenseMatrix a, MathNet.Numerics.LinearAlgebra.Double.DenseVector b, double alpha, double beta, MathNet.Numerics.LinearAlgebra.Double.DenseVector result)
    {
        MatrixMultiply(Transpose.DontTranspose, Transpose.DontTranspose, alpha, a.Values, a.RowCount, a.ColumnCount, b.Values, b.Count, 1, beta, result.Values);
    }

    /// <summary>
    /// result  = alpha * a * b + beta * result
    /// b and result must be non-overlapping
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void MatrixMultiply(MathNet.Numerics.LinearAlgebra.Double.DenseMatrix a, MathNet.Numerics.LinearAlgebra.Double.DenseMatrix b, double alpha, double beta, MathNet.Numerics.LinearAlgebra.Double.DenseMatrix result)
    {
        MatrixMultiply(Transpose.DontTranspose, Transpose.DontTranspose, alpha, a.Values, a.RowCount, a.ColumnCount, b.Values, b.RowCount, b.ColumnCount, beta, result.Values);
    }

    /// <summary>
    /// Multiplies two matrices and updates another with the result. c = alpha * a * b + beta * c
    /// Modernized from https://github.com/mathnet/mathnet-numerics/blob/v5.0.0/src/Providers.MKL/LinearAlgebra/MklLinearAlgebraProvider.Double.cs#L224
    /// </summary>
    /// <param name="transposeA">How to transpose the <paramref name="a"/> matrix.</param>
    /// <param name="transposeB">How to transpose the <paramref name="b"/> matrix.</param>
    /// <param name="alpha">The value to scale <paramref name="a"/> matrix.</param>
    /// <param name="a">The a matrix.</param>
    /// <param name="rowsA">The number of rows in the <paramref name="a"/> matrix.</param>
    /// <param name="columnsA">The number of columns in the <paramref name="a"/> matrix.</param>
    /// <param name="b">The b matrix</param>
    /// <param name="rowsB">The number of rows in the <paramref name="b"/> matrix.</param>
    /// <param name="columnsB">The number of columns in the <paramref name="b"/> matrix.</param>
    /// <param name="beta">The value to scale the <paramref name="c"/> matrix.</param>
    /// <param name="c">The c matrix.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void MatrixMultiply(Transpose transposeA, Transpose transposeB, double alpha, ReadOnlySpan<double> a, int rowsA, int columnsA, ReadOnlySpan<double> b, int rowsB, int columnsB, double beta, Span<double> c)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rowsA);
        ArgumentOutOfRangeException.ThrowIfNegative(columnsA);
        ArgumentOutOfRangeException.ThrowIfNegative(rowsB);
        ArgumentOutOfRangeException.ThrowIfNegative(columnsB);

        if (a.Length < (long)rowsA * columnsA)
        {
            ThrowSpanTooSmall(nameof(a));
        }

        if (b.Length < (long)rowsB * columnsB)
        {
            ThrowSpanTooSmall(nameof(b));
        }

        if (a.Overlaps(c))
        {
            ThrowOverlappingMemory(nameof(a), nameof(c));
        }

        if (b.Overlaps(c))
        {
            ThrowOverlappingMemory(nameof(b), nameof(c));
        }

        var m = transposeA == Transpose.DontTranspose ? rowsA : columnsA;
        var n = transposeB == Transpose.DontTranspose ? columnsB : rowsB;
        var k = transposeA == Transpose.DontTranspose ? columnsA : rowsA;
        var l = transposeB == Transpose.DontTranspose ? rowsB : columnsB;

        if (k != l)
        {
            ThrowMatrixDimensionMismatch();
        }

        if (c.Length != (long)m * n)
        {
            ThrowMatrixDimensionMismatch();
        }

        MklNative.d_matrix_multiply(transposeA, transposeB, m, n, k, alpha, a, b, beta, c);
    }

    /// <summary>
    /// Computes the dot product of x and y.
    /// Modernized from https://github.com/mathnet/mathnet-numerics/blob/v5.0.0/src/Providers.MKL/LinearAlgebra/MklLinearAlgebraProvider.Double.cs#L87
    /// </summary>
    /// <param name="x">The vector x.</param>
    /// <param name="y">The vector y.</param>
    /// <returns>The dot product of x and y.</returns>
    /// <remarks>This is equivalent to the DOT BLAS routine.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double DotProduct(ReadOnlySpan<double> x, ReadOnlySpan<double> y)
    {
        if (x.Length != y.Length)
        {
            ThrowVectorLengthMismatch();
        }

        return MklNative.d_dot_product(x.Length, x, y);
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowSpanTooSmall(string paramName)
    {
        throw new ArgumentException($"The span '{paramName}' is too small for the specified dimensions.", paramName);
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowOverlappingMemory(string inputParamName, string destParamName)
    {
        throw new ArgumentException($"The input span '{inputParamName}' overlaps with the destination span '{destParamName}'. MKL matrix multiplication does not support overlapping memory.", inputParamName);
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowMatrixDimensionMismatch()
    {
        throw new ArgumentException("Matrix dimensions must agree.");
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowVectorLengthMismatch()
    {
        throw new ArgumentException("The array arguments must have the same length.");
    }
}

