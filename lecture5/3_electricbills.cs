/// Description: Reads in a series of electric meters (in kilowatt-hours) from
/// a data file (terminating at -999) and displays the electric bills according to:
///  7 cents per kilowatt hour for the first 2000 hours, 
///  5 cents/kwh for the next 8000 hours, and 
///  4 cents for all kwh over 10000 hours.
using static System.Console;
using System.IO;

int[] kwh = new int[10];
int count = 0;


// A 'using' statement autamatically closes a file (steram) after completion

using (StreamReader file = new StreamReader("./data/lec5_electric.txt")){
    string? line;  // '?' means string could be null
    // ^^nullable string; 'TYPE?' means it could be a <TYPE>. or 'null'
    // '?' is the 'Nullifier' operator
    while((line = file.ReadLine()) != null){
        int hours = int.Parse(line);
        if (hours == -999) break;
        kwh[count] = hours;
        count++;

    }
}
for (int i = 0; i < count; i++){
    int hours = kwh[i];
    double cost = 0;
    if (hours <= 2000)
    cost = hours * 0.07;
    else if (cost <= 10_000)
    cost = (0.07 * 2000) + ( 0.05 * (hours - 2000));
    else
    cost = (0.07 * 2000) + (0.05 * 8000) + (0.04 * (hours - 10_000));
    WriteLine($"The cost of {hours} is ${cost:F2}");
}