using MathNet.Numerics.LinearAlgebra.Double;
using MathNet.Numerics.Providers.LinearAlgebra;

namespace MathNetHelper.Tests;

[TestClass]
public class MklWrapperTests
{
    [TestMethod]
    public void DotProduct_ValidInputs_ReturnsCorrectValue()
    {
        ReadOnlySpan<double> x = [1.0, 2.0, 3.0];
        ReadOnlySpan<double> y = [4.0, 5.0, 6.0];

        double result = MklWrapper.DotProduct(x, y);

        Assert.AreEqual(32.0, result, 1e-9);
    }

    [TestMethod]
    public void DotProduct_MismatchLength_ThrowsArgumentException()
    {
        double[] x = [1.0, 2.0, 3.0];
        double[] y = [4.0, 5.0];

        Assert.ThrowsExactly<ArgumentException>(() =>
            MklWrapper.DotProduct(x, y)
        );
    }

    [TestMethod]
    public void MatrixMultiply_DenseMatrixAndVector_ReturnsCorrectResult()
    {
        // 2x2 matrix:
        // [ 1.0  2.0 ]
        // [ 3.0  4.0 ]
        var matrix = DenseMatrix.OfColumnMajor(2, 2, [1.0, 3.0, 2.0, 4.0]);

        // 2-element vector:
        // [ 5.0 ]
        // [ 6.0 ]
        var vector = new DenseVector([5.0, 6.0]);
        var result = new DenseVector(2);

        MklWrapper.MatrixMultiply(matrix, vector, 1.0, 0.0, result);

        // Expected: [ 1*5 + 2*6, 3*5 + 4*6 ] = [ 17.0, 39.0 ]
        Assert.AreEqual(17.0, result[0], 1e-9);
        Assert.AreEqual(39.0, result[1], 1e-9);
    }

    [TestMethod]
    public void MatrixMultiply_DenseMatrixAndSpan_ReturnsCorrectResult()
    {
        var matrix = DenseMatrix.OfColumnMajor(2, 2, [1.0, 3.0, 2.0, 4.0]);
        ReadOnlySpan<double> vector = [5.0, 6.0];
        Span<double> result = stackalloc double[2];

        MklWrapper.MatrixMultiply(matrix, vector, 1.0, 0.0, result);

        Assert.AreEqual(17.0, result[0], 1e-9);
        Assert.AreEqual(39.0, result[1], 1e-9);
    }

    [TestMethod]
    public void MatrixMultiply_DenseMatrixAndDenseMatrix_ReturnsCorrectResult()
    {
        var a = DenseMatrix.OfColumnMajor(2, 3, [1.0, 4.0, 2.0, 5.0, 3.0, 6.0]);
        var b = DenseMatrix.OfColumnMajor(3, 2, [7.0, 9.0, 11.0, 8.0, 10.0, 12.0]);
        var c = new DenseMatrix(2, 2);

        MklWrapper.MatrixMultiply(a, b, 1.0, 0.0, c);

        Assert.AreEqual(58.0, c[0, 0], 1e-9);
        Assert.AreEqual(139.0, c[1, 0], 1e-9);
        Assert.AreEqual(64.0, c[0, 1], 1e-9);
        Assert.AreEqual(154.0, c[1, 1], 1e-9);
    }

    [TestMethod]
    public void MatrixMultiply_SimpleSpanOverload_ReturnsCorrectResult()
    {
        ReadOnlySpan<double> a = [1.0, 4.0, 2.0, 5.0, 3.0, 6.0];
        ReadOnlySpan<double> b = [7.0, 9.0, 11.0, 8.0, 10.0, 12.0];
        Span<double> c = stackalloc double[4];

        MklWrapper.MatrixMultiply(a, 2, 3, b, 3, 2, 1.0, 0.0, c);

        Assert.AreEqual(58.0, c[0], 1e-9);
        Assert.AreEqual(139.0, c[1], 1e-9);
        Assert.AreEqual(64.0, c[2], 1e-9);
        Assert.AreEqual(154.0, c[3], 1e-9);
    }

    [TestMethod]
    public void MatrixMultiplyWithUpdate_ValidSpans_ReturnsCorrectResult()
    {
        // A is 2x3 matrix (stored column-major):
        // [ 1.0  2.0  3.0 ]
        // [ 4.0  5.0  6.0 ]
        ReadOnlySpan<double> a = [1.0, 4.0, 2.0, 5.0, 3.0, 6.0];

        // B is 3x2 matrix (stored column-major):
        // [ 7.0  8.0 ]
        // [ 9.0  10.0 ]
        // [ 11.0 12.0 ]
        ReadOnlySpan<double> b = [7.0, 9.0, 11.0, 8.0, 10.0, 12.0];

        Span<double> c = stackalloc double[4];

        MklWrapper.MatrixMultiply(
            Transpose.DontTranspose,
            Transpose.DontTranspose,
            1.0,
            a, 2, 3,
            b, 3, 2,
            0.0,
            c
        );

        Assert.AreEqual(58.0, c[0], 1e-9);
        Assert.AreEqual(139.0, c[1], 1e-9);
        Assert.AreEqual(64.0, c[2], 1e-9);
        Assert.AreEqual(154.0, c[3], 1e-9);
    }

    [TestMethod]
    public void MatrixMultiplyWithUpdate_TransposedInputs_ReturnsCorrectResult()
    {
        // A is 3x2 matrix (stored column-major):
        // [ 1.0  4.0 ]
        // [ 2.0  5.0 ]
        // [ 3.0  6.0 ]
        ReadOnlySpan<double> a = [1.0, 2.0, 3.0, 4.0, 5.0, 6.0];

        // B is 3x2 matrix (stored column-major):
        ReadOnlySpan<double> b = [7.0, 9.0, 11.0, 8.0, 10.0, 12.0];

        Span<double> c = stackalloc double[4];

        // Compute C = A^T * B
        MklWrapper.MatrixMultiply(
            Transpose.Transpose,
            Transpose.DontTranspose,
            1.0,
            a, 3, 2, // A is 3x2, A^T is 2x3
            b, 3, 2, // B is 3x2
            0.0,
            c
        );

        Assert.AreEqual(58.0, c[0], 1e-9);
        Assert.AreEqual(139.0, c[1], 1e-9);
        Assert.AreEqual(64.0, c[2], 1e-9);
        Assert.AreEqual(154.0, c[3], 1e-9);
    }

    [TestMethod]
    public void MatrixMultiplyWithUpdate_OverlappingMemoryAAndC_ThrowsArgumentException()
    {
        double[] a = [1.0, 2.0, 3.0, 4.0];
        double[] b = [5.0, 6.0, 7.0, 8.0];

        // c overlaps with a
        Assert.ThrowsExactly<ArgumentException>(() =>
            MklWrapper.MatrixMultiply(
                Transpose.DontTranspose, Transpose.DontTranspose,
                1.0, a, 2, 2, b, 2, 2, 0.0, a
            )
        );
    }

    [TestMethod]
    public void MatrixMultiplyWithUpdate_OverlappingMemoryBAndC_ThrowsArgumentException()
    {
        double[] a = [1.0, 2.0, 3.0, 4.0];
        double[] b = [5.0, 6.0, 7.0, 8.0];

        // c overlaps with b
        Assert.ThrowsExactly<ArgumentException>(() =>
            MklWrapper.MatrixMultiply(
                Transpose.DontTranspose, Transpose.DontTranspose,
                1.0, a, 2, 2, b, 2, 2, 0.0, b
            )
        );
    }

    [TestMethod]
    public void MatrixMultiplyWithUpdate_SpanATooSmall_ThrowsArgumentException()
    {
        double[] aTooSmall = [1.0, 2.0];
        double[] b = [3.0, 4.0, 5.0, 6.0];
        double[] c = [0.0, 0.0, 0.0, 0.0];

        Assert.ThrowsExactly<ArgumentException>(() =>
            MklWrapper.MatrixMultiply(
                Transpose.DontTranspose, Transpose.DontTranspose,
                1.0, aTooSmall, 2, 2, b, 2, 2, 0.0, c
            )
        );
    }

    [TestMethod]
    public void MatrixMultiplyWithUpdate_SpanBTooSmall_ThrowsArgumentException()
    {
        double[] a = [1.0, 2.0, 3.0, 4.0];
        double[] bTooSmall = [5.0, 6.0];
        double[] c = [0.0, 0.0, 0.0, 0.0];

        Assert.ThrowsExactly<ArgumentException>(() =>
            MklWrapper.MatrixMultiply(
                Transpose.DontTranspose, Transpose.DontTranspose,
                1.0, a, 2, 2, bTooSmall, 2, 2, 0.0, c
            )
        );
    }

    [TestMethod]
    public void MatrixMultiplyWithUpdate_DimensionMismatchKAndL_ThrowsArgumentException()
    {
        double[] a = [1.0, 4.0, 2.0, 5.0, 3.0, 6.0];
        double[] b = [7.0, 8.0, 9.0, 10.0];
        double[] c = [0.0, 0.0, 0.0, 0.0];

        Assert.ThrowsExactly<ArgumentException>(() =>
            MklWrapper.MatrixMultiply(
                Transpose.DontTranspose, Transpose.DontTranspose,
                1.0, a, 2, 3, b, 2, 2, 0.0, c
            )
        );
    }

    [TestMethod]
    public void MatrixMultiplyWithUpdate_NegativeDimensions_ThrowsArgumentOutOfRangeException()
    {
        double[] a = [1.0, 2.0];
        double[] b = [3.0, 4.0];
        double[] c = [0.0, 0.0];

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            MklWrapper.MatrixMultiply(
                Transpose.DontTranspose, Transpose.DontTranspose,
                1.0, a, -1, 2, b, 2, 1, 0.0, c
            )
        );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            MklWrapper.MatrixMultiply(
                Transpose.DontTranspose, Transpose.DontTranspose,
                1.0, a, 2, -1, b, 2, 1, 0.0, c
            )
        );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            MklWrapper.MatrixMultiply(
                Transpose.DontTranspose, Transpose.DontTranspose,
                1.0, a, 2, 2, b, -1, 1, 0.0, c
            )
        );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            MklWrapper.MatrixMultiply(
                Transpose.DontTranspose, Transpose.DontTranspose,
                1.0, a, 2, 2, b, 2, -1, 0.0, c
            )
        );
    }

    [TestMethod]
    public void MatrixMultiplyWithUpdate_DestinationSpanSizeMismatch_ThrowsArgumentException()
    {
        double[] a = [1.0, 2.0, 3.0, 4.0];
        double[] b = [5.0, 6.0, 7.0, 8.0];
        double[] cLarger = new double[10]; // Expecting 2x2 = 4 elements

        Assert.ThrowsExactly<ArgumentException>(() =>
            MklWrapper.MatrixMultiply(
                Transpose.DontTranspose, Transpose.DontTranspose,
                1.0, a, 2, 2, b, 2, 2, 0.0, cLarger
            )
        );
    }
}
