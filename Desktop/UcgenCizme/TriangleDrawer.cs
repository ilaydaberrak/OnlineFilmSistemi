using System;

public static class TriangleDrawer
{
    public static void DrawTriangle(int size)
    {
        for (int i = 1; i <= size; i++)
        {
            Console.WriteLine(new string('*', i));
        }
    }
}
