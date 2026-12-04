/// Description: Demonstrates array slicing using the .. (range) operator.
using static System.Console; 

int[] numbers = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9 ];
WriteLine(string.Join( " ", numbers));

// Slice from index 3 up to (but excluding) index 7
int[] slice1 = numbers[3..7];   // { 3, 4, 5, 6 }
WriteLine(string.Join(" ",slice1));

// Slice from the beginning up to index 4
int[] slice2 = numbers[..4];    // { 0, 1, 2, 3 }
WriteLine(string.Join(" ",slice2));

// Slice from index 6 to the very end

int[] slice3 = numbers[6..]; // { 6, 7, 8, 9 }
WriteLine(string.Join(" ",slice3));