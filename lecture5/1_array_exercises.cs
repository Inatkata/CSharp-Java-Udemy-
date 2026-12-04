/// Description: Make an Array. Fill it with 19 random numbers from 20 to 90.
/// 1. Print the Array from the beginning to the end.
/// 2. Print the Array from the beginning to the end using a for-each loop.
/// 3. What number is in the middle of the array?
/// 4. What is the average of the first, last and middle numbers?
/// 5. Find the smallest and the largest number in the Array.
/// 6. Switch the largest and smallest numbers. Print the list.
/// 7. Create a new random number from 1 to 10 and insert.
///      it in the middle slot. Print the numbers.
/// 8. Add 10 to every number in the List. Print all.
/// 9. Replace the 3rd element in the array with 5 and 
///      print the number that was ousted.
/// 10. What numbers are in the 50s?
/// 11. What numbers are multiples of 4?
/// 12. Is there a 60 in the list?
/// 13. Check to see if all of the elements from 
///       front to back are in the same order from back to front.
/// 14. How many numbers are greater than the average?
/// 15. How many of the numbers are even?
/// 16. Copy all of the elements of the array into a new array, but in reverse order.
/// 17. Write a program to shift every element of an array circularly right. 
///       E.g., INPUT : 1 2 3 4 5 OUTPUT : 5 1 2 3 4
/// 18. Find the sum of all of the digits of all of the elements.
using System.Formats.Asn1;
using static System.Console;

/* Array declaration:
Empty       => TYPE[] name = new TYPE[capacity];
Preset OLD  => TYPE[] name = {a, b, c, d };
Preset NEW  => TYPE[] name = [a, b, c, d ];
Array indices start at 0 to length-1
*/

int[] dummy1 = new int[10]; //fixed capacity of 10 ints
int[] dummy2 = {1, 2, 3 };  // or new int[]{1, 2, 3 };
int[] dummy3 = [1, 2, 3 ];

Random rand = new Random();
int[] array = new int[19];

for ( int i = 0; i < array.Length; i++)
    array[i] = rand.Next(20, 91);  //set array at index i = new random [20 - 90]

// 1
for ( int i = 0; i < array.Length; i++)
    Write(array[i] + " ");
    WriteLine();


// 2
foreach (int temp in array)
    Write(temp + " ");
    WriteLine();

// 3
WriteLine("Middle number is: " + array[array.Length / 2]);

// 4
double avg = array[0] + array[array.Length -1] + array[array.Length / 2];
WriteLine("Avg of first, middle and last number is: " + (avg / 3));

// 5
int smallest = array[0];
int largest = array[0];
foreach( int num in array){
    if(num < smallest) smallest = num;
    if(num > largest)  largest = num;
}
WriteLine("Smallest: " + smallest);
WriteLine("Largest: " + largest);


// 6
int smallIndex = -1;
int largeIndex = -1;
for(int i = 0; i < array.Length; i++){
    if(array[i] == smallest) smallIndex = i;
    if(array[i] == largest) largeIndex = i;
}
int swap = array[smallIndex];
array[smallIndex] = array[largeIndex];
array[largeIndex] = swap;
// temp = x, x = y, y = temp;
//Tuple swap (Pythonic):
// (array[large], array[small]) = (array[small], array[large]); 

foreach(int x in array)
    Write(x + " ");
    WriteLine();


// 7

int randNum = rand.Next(1, 11);
array[array.Length / 2] = randNum;
foreach(int x in array)
    Write(x + " ");
    WriteLine();

// 8
for(int i = 0; i < array.Length; i++)
array[i] += 10;

foreach(int x in array)
    Write(x + " ");
    WriteLine();

// 9

int myThird = array[2];
array[2] = 5;
WriteLine("Removed third number is: " + myThird);

// 10

foreach(int num in array)
    if(num >= 50 && num < 60)
    Write(num + " ");
    WriteLine();

// 11

foreach(int n in array)
if(n % 4 == 0)
    Write(n + " ");
    WriteLine();

// 12

bool sixty = false;
foreach(int n in array)
if(n == 60) sixty = true;
    WriteLine("Contains 60? " + sixty); 

// 13

bool same = true;
for (int lcv = 0; lcv < array.Length; lcv++)
    if(array[lcv] != array[(array.Length -1) - lcv]);
    same = false;
WriteLine("Is array palindromic: " + same);

// 14
double average = 0;
foreach(int x in array) average += x;
average /= array.Length;

int avgCount = 0;
foreach(int x in array)
   if(x > average) avgCount++;
WriteLine($"There are {avgCount} numbers greater than the average {average}");

// 15
int evens = 0;
 foreach(int n in array)
if(n % 2 == 0) evens++;
    WriteLine($"There are {evens} even numbers");

// 16

int[] array2 = new int[array.Length];
for(int i = 0; i < array.Length; i++)
array2[i] = array[(array.Length - 1) - i];

foreach(int temp in array2)
    Write(temp + " ");
    WriteLine();

// 17

int last = array[^1]; // or array[array.Length -1];
int[] shifted = new int[array.Length];
shifted[0] = last;
for(int i = 1; i < array.Length; i++)
    shifted[i] = array [i - 1];

    WriteLine("Before: " + string.Join(" ", array));
    WriteLine("Shifted: " + string.Join(" ", shifted));

    // 18

int sum = 0;

foreach ( int num in array){
    int digitSum = 0;
    int temp = num;
    while (temp > 0){
        int n = temp % 10;
        temp /= 10;
        digitSum += n;
    }
    sum += digitSum;
}
WriteLine("Sum of all digits of all items: " + sum);