/// Description: Make a List (ArrayList). Fill it with 19 random numbers from 20 to 90.
/// 1. Print the List from the beginning to the end.
/// 2. Print the List from the beginning to the end using a for-each loop.
/// 3. What number is in the middle of the List?
/// 4. What is the average of the first, last and middle numbers?
/// 5. Find the smallest and the largest number in the List.
/// 6. Switch the largest with smallest number. Print the list.
/// 7. Create a new random from 1 to 10 and insert 
///      it in the middle slot. Print the numbers.
/// 8. Add 10 to every number in the List. Print all.
/// 9. Replace the 3rd element in the array with 5 and 
///      print the number that was ousted.
/// 10. What numbers are in the 50s?
/// 11. What numbers are multiples of 4?
using static System.Console;

/*
Lists/Dynamic Arrays are "infinitely"-sized,
add/remove on the fly and the list will grow/shrink
accordingly with no empty slots (to us at least)

Generically.typed; declare as:
Traditional:  List<TYPE> list = new List<TYPE>();
Simplified:   List<TYPE> list = new();
Modern:       List<TYPE> list = [];

Methods to know:
Add(obj), Insert(index, obj), RemoveAt(index), IndexOf(obj),
Count(), 
No get/set like Java ArrayLists; just use [] operator
*/

Random rand = new();
List<int> list = [];
for(int i = 0; i < 19; i++)
list.Add(rand.Next(20, 91));

// 1
for(int i = 0; i < list.Count; i++)
    Write(list[i] + " ");
    WriteLine();
// or simply WriteLine(string.Join(" ", list));

// 2
foreach (int x in list)
    Write( x + " ");
    WriteLine();

// 3
WriteLine("Middle number: " + list[list.Count / 2]);

// 4
double avg = list[0] + list[^1] + list[list.Count / 2];
WriteLine("Avg of first/middle/last: " + (avg / 3));

// 5
int smallest = list[0];
int largest = list[0];
foreach (int num in list){
    if(num < smallest) smallest = num;
    if(num > largest) largest = num;
}
WriteLine("Smallest: " + smallest);
WriteLine("Largest: " + largest);

// 6
int smallIndex = -1;
int largeIndex = -1;
for (int i = 0; i < list.Count; i++){
    if(list[i] == smallest) smallIndex = i;
    if(list[i] == largest) largeIndex = i;
}

// Tuple swap:
(list[largeIndex], list[smallIndex]) = (list[largeIndex], list[smallIndex]);

foreach (int x in list)
    Write(x + " ");
    WriteLine();

// 7
int randNum = rand.Next(1, 10);
list[list.Count / 2] = randNum;
WriteLine(string.Join(" ", list));

// 8
for (int i = 0; i < list.Count; i++)
    list[i] += 10;
    WriteLine(string.Join(" ", list));

// 9
int third = list[2];
list[2] = 5;
WriteLine("Old third: " + third);

// 10
foreach (int num in list)
    // if(num >= 50 && num <= 59)   //or, using new pattern matching combinators (with 'is')
    if(num is <= 50 and <= 59)      // and, or, not => only used with 'is' operator
    Write(num + " ");
    WriteLine();

// 11
for (int i = 0; i < list.Count; i++)
    if (list[i] % 4 == 0)
    Write(list[i] + " ");
    WriteLine();