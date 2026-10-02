using System;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Adds vectors in parallel
/// </summary>
public struct ParallelAddVectors : IJobParallelFor
{
    [ReadOnly]
    public NativeArray<Vector3> A;
    [ReadOnly]
    public NativeArray<Vector3> B;
    public NativeArray<Vector3> outVectors;

    // Parallel execution
    public void Execute(int index)
    {
        outVectors[index] = A[index] + B[index];
    }

    /// <summary>
    /// Adds A vectors to B vectors
    /// </summary>
    /// <param name="A">A vectors</param>
    /// <param name="B">B vectors</param>
    /// <returns>Resulting vectors</returns>
    public static Vector3[] Execute(Vector3[] A, Vector3[] B)
    {
        Vector3[] output = new Vector3[A.Length];

        if (A.Length == B.Length)
        {
            NativeArray<Vector3> ANative = new NativeArray<Vector3>(A.Length, Allocator.TempJob);
            for (int i = 0; i < A.Length; i++)
                ANative[i] = A[i];
            NativeArray<Vector3> BNative = new NativeArray<Vector3>(B.Length, Allocator.TempJob);
            for (int i = 0; i < B.Length; i++)
                BNative[i] = B[i];

            ParallelAddVectors job = new ParallelAddVectors();

            job.A = ANative;
            job.B = BNative;
            job.outVectors = new NativeArray<Vector3>(A.Length, Allocator.TempJob);

            JobHandle handle = job.Schedule(ANative.Length, ANative.Length);

            handle.Complete();

            ANative.Dispose();
            BNative.Dispose();

            for (int i = 0; i < output.Length; i++)
                output[i] = job.outVectors[i];
        }

        return output;
    }
}