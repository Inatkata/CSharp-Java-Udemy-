/// Description: Reads a set of cars with their miles and gallons used from an external data file, 
/// then calculates the MPG (rounded to the nearest 10th gal) of each car and displays it
using static System.Console;

List<string> cars = [];
List<double> mpgs = [];

using (StreamReader file = new("./data/lec7_cars.txt")) {
    string? line;
    while ((line = file.ReadLine()) != null) {
        string car = line.Trim();
        int miles = int.Parse(file.ReadLine());
        int gallons = int.Parse(file.ReadLine());
        cars.Add(car);
        mpgs.Add((double)miles / gallons);
    }
}

for (int i = 0; i < cars.Count; i++)
    WriteLine($"{cars[i]} avereged {mpgs[i]:F1} m/g");