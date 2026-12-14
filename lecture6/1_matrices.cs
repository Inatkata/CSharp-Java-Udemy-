/// Description: Reads a 5x5 2D array from an external data file,
/// finds the largest element in each row, stores it in a sixth column,
/// and displays the resulting 5x6 array.
using static System.Console;
/* Jagged (2D) Array:
TYPE[][] array = new TYPE[rows][];
for (int r = 0; r < rows; r++)
    array[r] = new TYPE[cols];

More like Java syntax, but no inline declaration of columns since rows ca be different widths:

int[][] arr = new int[3][];
arr[0] = new int[2];
arr[1] = new int[5];
arr[2] = new int[3];

*/

// Read in 5x5 matrix, store in 5x6
int[][] matrix = new int[5][];
int count = 0;
string filePath = "./data/lec6_matrix.txt";
// use ./ for current Folder, or ../ for an upper one

try{
    // if(!File.Exists(filePath)) return;
    foreach (string line in File.ReadLines(filePath)){
        int[] row = new int[6];
        string[] columns = line.Split(' ');
        for (int i = 0; i < columns.Length; i++)
            row[i] = int.Parse(columns[i]);
            matrix[count++] = row;         
    }

    for (int r = 0; r < matrix.Length; r++){
        int rowMax = matrix[r][0]; // or int.Min;
        for (int c = 0; c < matrix[r].Length - 1; c++){
            if(matrix[r][c] > rowMax)
               rowMax = matrix[r][c];
        }
        matrix[r][5] = rowMax;
    }

    foreach (int[] row in matrix){
        foreach (int c in row)
            Write ( c + " ");
            WriteLine();
    }
} catch (IOException){
    WriteLine("File not found");
} catch (Exception ex){
    WriteLine($"Failed to process file: {ex.Message}");
}