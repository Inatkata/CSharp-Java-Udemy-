/// Description: Reads a 5x5 2D array from an external data file, displays it,
/// transposes it (swaps all rows and columns), and displays the transposed array.
using System.Data.Common;
using System.Runtime.CompilerServices;
using static System.Console;

/* Multidimensional (2D) array:
TYPE[,] array = new TYPE[rows, cols];
Much easier to add more dimensions than in jagged array,
but all rows are the same width


3D array   => TYPE[,,] array = new TYPE[rows, cols, layers];
3D jagged  => TYPE[][][] array = new TYPE[rows][][];


*/
int[,] matrix = new int[5, 5];
string filePath = "./data/lec6_matrix.txt";
int count = 0;
try{
    // Read in matrix row-Major (r0 -> all cols, r1 -> all cols, ...)
    foreach (string line in File.ReadLines(filePath))
    {
        string[] cols = line.Split(' ');
        for (int c = 0; c < cols.Length; c++)
            matrix[count, c] = int.Parse(cols[c]);
            count++;
    }
    WriteLine("Original: ");
    for (int r = 0; r < matrix.GetLength(0); r++)
        for (int c = 0; c < matrix.GetLength(1); c++)
        {
            Write(matrix[r, c] + " ");
            WriteLine();
        }
    
// Copy matrix transposed using Column-Major order (c0 -> all rows, c1 -> all rows, ...)
int[,] transpose = new int[5, 5];
for (int c = 0; c < matrix.GetLength(1); c++)
    for (int r = 0; r < matrix.GetLength(0); r++)
        transpose[r, c] = matrix[c, r];
        WriteLine("\nTransposed: ");
        for (int r = 0; r < transpose.GetLength(0); r++)
        {
            for (int c = 0; c < transpose.GetLength(1); c++)
                 Write( transpose[r, c] + " ");
                 WriteLine();
            
        }
} catch (IOException){
    WriteLine("File not found");
}