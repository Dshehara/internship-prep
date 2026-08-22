Console.WriteLine("---Test 1 : Invalid number ---");
try
{
    string input = "abc";
    int number = int.Parse(input);
    Console.WriteLine("Pased: " + number);
}
catch (Exception ex)
{
    Console.WriteLine("Error caught: " + ex.Message);
}
finally
{
    Console.WriteLine("Test 1 finished.");
}

Console.WriteLine("\n---Test 2: valid number---");
try
{
    string input = "42";
    int number = int.Parse(input);
    Console.WriteLine("Parsed: " + number);

}
catch (Exception ex)
{
    Console.WriteLine("Error caught: " + ex.Message);
}
finally
{
    Console.WriteLine("Test 2 finished.");
}

Console.WriteLine("\n---Test 3: Divided by zero---");
try
{
    int a = 10;
    int b = 0;
    int result = a/b;
    Console.WriteLine("Result: " + result);
}
catch (Exception ex)
{
    Console.WriteLine("Error caught: " +ex.Message);
}
finally
{
    Console.WriteLine("Test 3 finished.");
}

try
{
    List<int> numbers = new List<int>() { 1, 2, 3, };
    Console.WriteLine(numbers[10]);
}
catch (Exception error)
{
    Console.WriteLine("Could not get item: " + error.Message);
}
finally
{
    Console.WriteLine("Test finished.");
}
    

