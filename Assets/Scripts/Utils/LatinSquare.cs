using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class LatinSquare
{
    public static int[][] GetSquare(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n must be a positive integer");
        }
        var square = new int[n][];
        var first = GenerateFirstRow(n);
        for (int i = 0; i < n; i++)
        {
            square[i] = new int[n];
            for (int j = 0; j < n; j++)
            {
                square[i][j] = (first[j] + i) % n;
            }
            if (n % 2 != 0)
            {
                Array.Reverse(square[i]);
            }
        }
        return square;
    }

    public static int[] GetRow(int n, int r)
    {
        return GetSquare(n)[r];
    }

    private static int[] GenerateFirstRow(int n)
    {
        int[] row = new int[n];
        int left = 1, right = n - 1;
        bool toggle = true;
        for (int i = 1; i < n; i++)
        {
            if (toggle)
            {
                row[i] = left++;
            }
            else
            {
                row[i] = right--;
            }
            toggle = !toggle;
        }
        return row;
    }
}
