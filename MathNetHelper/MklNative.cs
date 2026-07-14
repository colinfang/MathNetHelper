// copied from https://github.com/mathnet/mathnet-numerics/blob/v5.0.0/src/Providers.MKL/SafeNativeMethods.cs
// Replaced DllImport with LibraryImport
using System.Runtime.InteropServices;
using MathNet.Numerics.Providers.LinearAlgebra;
using CallConvCdecl = System.Runtime.CompilerServices.CallConvCdecl;
using Complex = System.Numerics.Complex;
using Complex32 = MathNet.Numerics.Complex32;

namespace MathNetHelper;

#pragma warning disable CA5392
#pragma warning disable CA1707
#pragma warning disable CA1401

/// <summary>
/// P/Invoke methods to the native math libraries.
/// </summary>
public static partial class MklNative
{
    /// <summary>
    /// Name of the native DLL.
    /// </summary>
    public const string DllName = "libMathNetNumericsMKL";

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int query_capability(int capability);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void set_consistency_mode(int mode);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void set_vml_mode(uint mode);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void set_max_threads(int num_threads);

    #region Memory
    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void free_buffers();

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void thread_free_buffers();

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int disable_fast_mm();

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long mem_stat(out int allocatedBuffers);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial long peak_mem_usage(int mode);

    #endregion Memory

    #region BLAS

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void s_axpy(int n, float alpha, ReadOnlySpan<float> x, Span<float> y);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void d_axpy(int n, double alpha, ReadOnlySpan<double> x, Span<double> y);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void c_axpy(int n, Complex32 alpha, ReadOnlySpan<Complex32> x, Span<Complex32> y);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void z_axpy(int n, Complex alpha, ReadOnlySpan<Complex> x, Span<Complex> y);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void s_scale(int n, float alpha, Span<float> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void d_scale(int n, double alpha, Span<double> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void c_scale(int n, Complex32 alpha, Span<Complex32> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void z_scale(int n, Complex alpha, Span<Complex> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float s_dot_product(int n, ReadOnlySpan<float> x, ReadOnlySpan<float> y);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial double d_dot_product(int n, ReadOnlySpan<double> x, ReadOnlySpan<double> y);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Complex32 c_dot_product(int n, ReadOnlySpan<Complex32> x, ReadOnlySpan<Complex32> y);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial Complex z_dot_product(int n, ReadOnlySpan<Complex> x, ReadOnlySpan<Complex> y);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void s_matrix_multiply(Transpose transA, Transpose transB, int m, int n, int k, float alpha, ReadOnlySpan<float> x, ReadOnlySpan<float> y, float beta, Span<float> c);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void d_matrix_multiply(Transpose transA, Transpose transB, int m, int n, int k, double alpha, ReadOnlySpan<double> x, ReadOnlySpan<double> y, double beta, Span<double> c);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void c_matrix_multiply(Transpose transA, Transpose transB, int m, int n, int k, Complex32 alpha, ReadOnlySpan<Complex32> x, ReadOnlySpan<Complex32> y, Complex32 beta, Span<Complex32> c);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void z_matrix_multiply(Transpose transA, Transpose transB, int m, int n, int k, Complex alpha, ReadOnlySpan<Complex> x, ReadOnlySpan<Complex> y, Complex beta, Span<Complex> c);

    #endregion BLAS

    #region LAPACK

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float s_matrix_norm(byte norm, int rows, int columns, ReadOnlySpan<float> a);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial double d_matrix_norm(byte norm, int rows, int columns, ReadOnlySpan<double> a);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial float c_matrix_norm(byte norm, int rows, int columns, ReadOnlySpan<Complex32> a);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial double z_matrix_norm(byte norm, int rows, int columns, ReadOnlySpan<Complex> a);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_cholesky_factor(int n, Span<float> a);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_cholesky_factor(int n, Span<double> a);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_cholesky_factor(int n, Span<Complex32> a);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_cholesky_factor(int n, Span<Complex> a);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_lu_factor(int n, Span<float> a, Span<int> ipiv);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_lu_factor(int n, Span<double> a, Span<int> ipiv);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_lu_factor(int n, Span<Complex32> a, Span<int> ipiv);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_lu_factor(int n, Span<Complex> a, Span<int> ipiv);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_lu_inverse(int n, Span<float> a);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_lu_inverse(int n, Span<double> a);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_lu_inverse(int n, Span<Complex32> a);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_lu_inverse(int n, Span<Complex> a);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_lu_inverse_factored(int n, Span<float> a, Span<int> ipiv);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_lu_inverse_factored(int n, Span<double> a, Span<int> ipiv);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_lu_inverse_factored(int n, Span<Complex32> a, Span<int> ipiv);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_lu_inverse_factored(int n, Span<Complex> a, Span<int> ipiv);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_lu_solve_factored(int n, int nrhs, ReadOnlySpan<float> a, Span<int> ipiv, Span<float> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_lu_solve_factored(int n, int nrhs, ReadOnlySpan<double> a, Span<int> ipiv, Span<double> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_lu_solve_factored(int n, int nrhs, ReadOnlySpan<Complex32> a, Span<int> ipiv, Span<Complex32> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_lu_solve_factored(int n, int nrhs, ReadOnlySpan<Complex> a, Span<int> ipiv, Span<Complex> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_lu_solve(int n, int nrhs, ReadOnlySpan<float> a, Span<float> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_lu_solve(int n, int nrhs, ReadOnlySpan<double> a, Span<double> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_lu_solve(int n, int nrhs, ReadOnlySpan<Complex32> a, Span<Complex32> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_lu_solve(int n, int nrhs, ReadOnlySpan<Complex> a, Span<Complex> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_cholesky_solve(int n, int nrhs, ReadOnlySpan<float> a, Span<float> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_cholesky_solve(int n, int nrhs, ReadOnlySpan<double> a, Span<double> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_cholesky_solve(int n, int nrhs, ReadOnlySpan<Complex32> a, Span<Complex32> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_cholesky_solve(int n, int nrhs, ReadOnlySpan<Complex> a, Span<Complex> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_cholesky_solve_factored(int n, int nrhs, ReadOnlySpan<float> a, Span<float> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_cholesky_solve_factored(int n, int nrhs, ReadOnlySpan<double> a, Span<double> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_cholesky_solve_factored(int n, int nrhs, ReadOnlySpan<Complex32> a, Span<Complex32> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_cholesky_solve_factored(int n, int nrhs, ReadOnlySpan<Complex> a, Span<Complex> b);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_qr_factor(int m, int n, Span<float> r, Span<float> tau, Span<float> q);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_qr_factor(int m, int n, Span<double> r, Span<double> tau, Span<double> q);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_qr_factor(int m, int n, Span<Complex32> r, Span<Complex32> tau, Span<Complex32> q);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_qr_factor(int m, int n, Span<Complex> r, Span<Complex> tau, Span<Complex> q);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_qr_thin_factor(int m, int n, Span<float> q, Span<float> tau, Span<float> r);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_qr_thin_factor(int m, int n, Span<double> q, Span<double> tau, Span<double> r);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_qr_thin_factor(int m, int n, Span<Complex32> q, Span<Complex32> tau, Span<Complex32> r);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_qr_thin_factor(int m, int n, Span<Complex> q, Span<Complex> tau, Span<Complex> r);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_qr_solve(int m, int n, int bn, ReadOnlySpan<float> r, ReadOnlySpan<float> b, Span<float> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_qr_solve(int m, int n, int bn, ReadOnlySpan<double> r, ReadOnlySpan<double> b, Span<double> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_qr_solve(int m, int n, int bn, ReadOnlySpan<Complex32> r, ReadOnlySpan<Complex32> b, Span<Complex32> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_qr_solve(int m, int n, int bn, ReadOnlySpan<Complex> r, ReadOnlySpan<Complex> b, Span<Complex> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_qr_solve_factored(int m, int n, int bn, ReadOnlySpan<float> r, ReadOnlySpan<float> b, ReadOnlySpan<float> tau, Span<float> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_qr_solve_factored(int m, int n, int bn, ReadOnlySpan<double> r, ReadOnlySpan<double> b, ReadOnlySpan<double> tau, Span<double> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_qr_solve_factored(int m, int n, int bn, ReadOnlySpan<Complex32> r, ReadOnlySpan<Complex32> b, ReadOnlySpan<Complex32> tau, Span<Complex32> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_qr_solve_factored(int m, int n, int bn, ReadOnlySpan<Complex> r, ReadOnlySpan<Complex> b, ReadOnlySpan<Complex> tau, Span<Complex> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_svd_factor([MarshalAs(UnmanagedType.U1)] bool computeVectors, int m, int n, Span<float> a, Span<float> s, Span<float> u, Span<float> v);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_svd_factor([MarshalAs(UnmanagedType.U1)] bool computeVectors, int m, int n, Span<double> a, Span<double> s, Span<double> u, Span<double> v);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_svd_factor([MarshalAs(UnmanagedType.U1)] bool computeVectors, int m, int n, Span<Complex32> a, Span<Complex32> s, Span<Complex32> u, Span<Complex32> v);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_svd_factor([MarshalAs(UnmanagedType.U1)] bool computeVectors, int m, int n, Span<Complex> a, Span<Complex> s, Span<Complex> u, Span<Complex> v);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_eigen([MarshalAs(UnmanagedType.U1)] bool isSymmetric, int n, ReadOnlySpan<float> a, Span<float> vectors, Span<Complex> values, Span<float> d);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_eigen([MarshalAs(UnmanagedType.U1)] bool isSymmetric, int n, ReadOnlySpan<double> a, Span<double> vectors, Span<Complex> values, Span<double> d);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_eigen([MarshalAs(UnmanagedType.U1)] bool isSymmetric, int n, ReadOnlySpan<Complex32> a, Span<Complex32> vectors, Span<Complex> values, Span<Complex32> d);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_eigen([MarshalAs(UnmanagedType.U1)] bool isSymmetric, int n, ReadOnlySpan<Complex> a, Span<Complex> vectors, Span<Complex> values, Span<Complex> d);

    #endregion LAPACK

    #region Vector Functions

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void s_vector_add(int n, ReadOnlySpan<float> x, ReadOnlySpan<float> y, Span<float> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void s_vector_subtract(int n, ReadOnlySpan<float> x, ReadOnlySpan<float> y, Span<float> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void s_vector_multiply(int n, ReadOnlySpan<float> x, ReadOnlySpan<float> y, Span<float> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void s_vector_divide(int n, ReadOnlySpan<float> x, ReadOnlySpan<float> y, Span<float> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void s_vector_power(int n, ReadOnlySpan<float> x, ReadOnlySpan<float> y, Span<float> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void d_vector_add(int n, ReadOnlySpan<double> x, ReadOnlySpan<double> y, Span<double> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void d_vector_subtract(int n, ReadOnlySpan<double> x, ReadOnlySpan<double> y, Span<double> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void d_vector_multiply(int n, ReadOnlySpan<double> x, ReadOnlySpan<double> y, Span<double> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void d_vector_divide(int n, ReadOnlySpan<double> x, ReadOnlySpan<double> y, Span<double> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void d_vector_power(int n, ReadOnlySpan<double> x, ReadOnlySpan<double> y, Span<double> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void c_vector_add(int n, ReadOnlySpan<Complex32> x, ReadOnlySpan<Complex32> y, Span<Complex32> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void c_vector_subtract(int n, ReadOnlySpan<Complex32> x, ReadOnlySpan<Complex32> y, Span<Complex32> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void c_vector_multiply(int n, ReadOnlySpan<Complex32> x, ReadOnlySpan<Complex32> y, Span<Complex32> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void c_vector_divide(int n, ReadOnlySpan<Complex32> x, ReadOnlySpan<Complex32> y, Span<Complex32> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void c_vector_power(int n, ReadOnlySpan<Complex32> x, ReadOnlySpan<Complex32> y, Span<Complex32> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void z_vector_add(int n, ReadOnlySpan<Complex> x, ReadOnlySpan<Complex> y, Span<Complex> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void z_vector_subtract(int n, ReadOnlySpan<Complex> x, ReadOnlySpan<Complex> y, Span<Complex> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void z_vector_multiply(int n, ReadOnlySpan<Complex> x, ReadOnlySpan<Complex> y, Span<Complex> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void z_vector_divide(int n, ReadOnlySpan<Complex> x, ReadOnlySpan<Complex> y, Span<Complex> result);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void z_vector_power(int n, ReadOnlySpan<Complex> x, ReadOnlySpan<Complex> y, Span<Complex> result);

    #endregion  Vector Functions

    #region FFT

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int x_fft_free(ref IntPtr handle);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_fft_create(out IntPtr handle, int n, double forward_scale, double backward_scale);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_fft_create(out IntPtr handle, int n, float forward_scale, float backward_scale);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_fft_create(out IntPtr handle, int n, double forward_scale, double backward_scale);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_fft_create(out IntPtr handle, int n, float forward_scale, float backward_scale);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_fft_create_multidim(out IntPtr handle, int dimensions, ReadOnlySpan<int> n, double forward_scale, double backward_scale);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_fft_create_multidim(out IntPtr handle, int dimensions, ReadOnlySpan<int> n, float forward_scale, float backward_scale);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_fft_forward(IntPtr handle, Span<Complex> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_fft_forward(IntPtr handle, Span<Complex32> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_fft_forward(IntPtr handle, Span<double> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_fft_forward(IntPtr handle, Span<float> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_fft_backward(IntPtr handle, Span<Complex> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_fft_backward(IntPtr handle, Span<Complex32> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_fft_backward(IntPtr handle, Span<double> x);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_fft_backward(IntPtr handle, Span<float> x);

    #endregion FFT

    #region Direct Sparse Solver

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int s_dss_solve(int matrixStructure, int matrixType, int systemType,
        int rowCount, int columnCount, int nonZerosCount, ReadOnlySpan<int> rowPointers, ReadOnlySpan<int> columnIndices, ReadOnlySpan<float> values,
        int nRhs, Span<float> rhs, Span<float> solution);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int d_dss_solve(int matrixStructure, int matrixType, int systemType,
        int rowCount, int columnCount, int nonZerosCount, ReadOnlySpan<int> rowPointers, ReadOnlySpan<int> columnIndices, ReadOnlySpan<double> values,
        int nRhs, Span<double> rhs, Span<double> solution);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int c_dss_solve(int matrixStructure, int matrixType, int systemType,
        int rowCount, int columnCount, int nonZerosCount, ReadOnlySpan<int> rowPointers, ReadOnlySpan<int> columnIndices, ReadOnlySpan<Complex32> values,
        int nRhs, Span<Complex32> rhs, Span<Complex32> solution);

    [LibraryImport(DllName, SetLastError = false)]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial int z_dss_solve(int matrixStructure, int matrixType, int systemType,
        int rowCount, int columnCount, int nonZerosCount, ReadOnlySpan<int> rowPointers, ReadOnlySpan<int> columnIndices, ReadOnlySpan<Complex> values,
        int nRhs, Span<Complex> rhs, Span<Complex> solution);

    #endregion Direct Sparse Solver
}
