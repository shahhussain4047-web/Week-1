


using System;

static string ReadNonEmpty(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(s))
            return s.Trim();
        Console.WriteLine("Input cannot be blank. Please try again.");
    }
}

string first = ReadNonEmpty("Enter first name: ");
string last = ReadNonEmpty("Enter last name: ");

char f = char.ToUpperInvariant(first[0]);
char l = char.ToUpperInvariant(last[0]);

// Title-case names nicely without external libs
string Proper(string s) => s.Length == 0 ? s :
    char.ToUpperInvariant(s[0]) + (s.Length > 1 ? s.Substring(1).ToLowerInvariant() : "");

Console.WriteLine($"Hello, {Proper(first)} {Proper(last)} ({f}.{l}.)");


using System;

int count = 0;
long sum = 0;
int? min = null, max = null;

while (true)
{
    Console.Write("Enter an integer or press Enter to finish: ");
    var line = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(line))
        break;

    if (int.TryParse(line, out int n))
    {
        count++;
        sum += n;
        if (min is null || n < min) min = n;
        if (max is null || n > max) max = n;
    }
    else
    {
        Console.WriteLine("Not a valid whole number. Try again.");
    }
}

if (count > 0)
{
    double avg = sum / (double)count;
    Console.WriteLine($"Count: {count}");
    Console.WriteLine($"Min:   {min}");
    Console.WriteLine($"Max:   {max}");
    Console.WriteLine($"Avg:   {avg:F2}");
}
else
{
    Console.WriteLine("No numbers were entered.");
}


using System;

const int maxAttempts = 3;
int attempts = 0;

while (attempts < maxAttempts)
{
    Console.Write("Enter an integer: ");
    var s = Console.ReadLine();
    if (int.TryParse(s, out int value))
    {
        Console.WriteLine($"You entered: {value}");
        return;
    }
    attempts++;
    Console.WriteLine($"That was not a valid integer. Attempts left: {maxAttempts - attempts}");
}

Console.WriteLine("Sorry, maximum attempts reached. Exiting.");


using System;

static string ReadText(string label)
{
    Console.Write(label);
    var s = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(s))
        throw new ArgumentException($"{label.TrimEnd(':')} cannot be empty.");
    return s.Trim();
}

try
{
    string name = ReadText("Name: ");
    string city = ReadText("City: ");

    Console.Write("Age: ");
    var ageText = Console.ReadLine();
    if (!int.TryParse(ageText, out int age) || age < 1 || age > 120)
        throw new ArgumentException("Age must be a whole number between 1 and 120.");

    Console.WriteLine();
    Console.WriteLine($"Name: {name}");
    Console.WriteLine($"Age:  {age}");
    Console.WriteLine($"City: {city}");
}
catch (Exception ex)
{
    Console.WriteLine($"Input error: {ex.Message}");
}



using System;

static int ReadInt(string prompt, Func<int, bool>? validator = null, string? err = null)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (int.TryParse(s, out int v) && (validator == null || validator(v)))
            return v;
        Console.WriteLine(err ?? "Invalid number. Try again.");
    }
}

int N = ReadInt("How many readings (N > 0): ", v => v > 0, "N must be greater than 0.");

int[] temps = new int[N];
for (int i = 0; i < N; i++)
{
    temps[i] = ReadInt($"Temp #{i + 1}: ");
}

// Stats
int min = temps[0], max = temps[0];
long sum = 0;
for (int i = 0; i < N; i++)
{
    int t = temps[i];
    if (t < min) min = t;
    if (t > max) max = t;
    sum += t;
}
double avg = sum / (double)N;

Console.WriteLine();
Console.WriteLine($"Min: {min}");
Console.WriteLine($"Max: {max}");
Console.WriteLine($"Avg: {avg:F2}");

// Simple bucketed histogram
int bins = Math.Min(5, Math.Max(1, max == min ? 1 : 5));
int range = Math.Max(1, max - min + 1);
int width = Math.Max(1, (int)Math.Ceiling(range / (double)bins));
int[] counts = new int[bins];

foreach (var t in temps)
{
    int idx = Math.Min(bins - 1, (t - min) / width);
    counts[idx]++;
}

Console.WriteLine();
Console.WriteLine("Histogram:");
for (int i = 0; i < bins; i++)
{
    int start = min + i * width;
    int end = Math.Min(max, start + width - 1);
    Console.Write($"{start,4} to {end,4}: ");
    Console.WriteLine(new string('*', counts[i]));
}


using System;

double? lastChoice = null; // store last menu option number

double ReadDouble(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (double.TryParse(s, out double v))
            return v;
        Console.WriteLine("Invalid number. Try again.");
    }
}

int? ReadChoice()
{
    Console.Write("Select option: ");
    string? s = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(s))
        return null; // signal to reuse lastChoice if available
    return int.TryParse(s, out int c) ? c : -1;
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Unit Converter Pro");
    Console.WriteLine("1) Kilometers to Miles");
    Console.WriteLine("2) Miles to Kilometers");
    Console.WriteLine("3) Kilograms to Pounds");
    Console.WriteLine("4) Pounds to Kilograms");
    Console.WriteLine("5) Celsius to Fahrenheit");
    Console.WriteLine("6) Fahrenheit to Celsius");
    Console.WriteLine("7) Meters to Feet");
    Console.WriteLine("8) Feet to Meters");
    Console.WriteLine("9) Exit");
    if (lastChoice.HasValue)
        Console.WriteLine($"Press Enter to repeat last choice ({lastChoice.Value:F0})");

    int? choice = ReadChoice();
    if (!choice.HasValue)
    {
        if (!lastChoice.HasValue)
        {
            Console.WriteLine("No previous choice to repeat.");
            continue;
        }
        choice = (int)lastChoice.Value;
    }

    if (choice == 9) break;

    switch (choice)
    {
        case 1:
            {
                double km = ReadDouble("Kilometers: ");
                double mi = km * 0.621371;
                Console.WriteLine($"{km:F2} km = {mi:F2} mi");
                lastChoice = 1;
                break;
            }
        case 2:
            {
                double mi = ReadDouble("Miles: ");
                double km = mi / 0.621371;
                Console.WriteLine($"{mi:F2} mi = {km:F2} km");
                lastChoice = 2;
                break;
            }
        case 3:
            {
                double kg = ReadDouble("Kilograms: ");
                double lb = kg * 2.20462262185;
                Console.WriteLine($"{kg:F2} kg = {lb:F2} lb");
                lastChoice = 3;
                break;
            }
        case 4:
            {
                double lb = ReadDouble("Pounds: ");
                double kg = lb / 2.20462262185;
                Console.WriteLine($"{lb:F2} lb = {kg:F2} kg");
                lastChoice = 4;
                break;
            }
        case 5:
            {
                double c = ReadDouble("Celsius: ");
                double f = c * 9.0 / 5.0 + 32.0;
                Console.WriteLine($"{c:F2} °C = {f:F2} °F");
                lastChoice = 5;
                break;
            }
        case 6:
            {
                double f = ReadDouble("Fahrenheit: ");
                double c = (f - 32.0) * 5.0 / 9.0;
                Console.WriteLine($"{f:F2} °F = {c:F2} °C");
                lastChoice = 6;
                break;
            }
        case 7:
            {
                double m = ReadDouble("Meters: ");
                double ft = m * 3.280839895;
                Console.WriteLine($"{m:F2} m = {ft:F2} ft");
                lastChoice = 7;
                break;
            }
        case 8:
            {
                double ft = ReadDouble("Feet: ");
                double m = ft / 3.280839895;
                Console.WriteLine($"{ft:F2} ft = {m:F2} m");
                lastChoice = 8;
                break;
            }
        default:
            Console.WriteLine("Invalid option. Please choose 1 to 9.");
            break;
    }
}

Console.WriteLine("Goodbye.");
