using CalculatorApp;

Calculator calc = new Calculator();

// Read input from the user
Console.Write("First number: ");
double a = double.Parse(Console.ReadLine()!);

Console.Write("Operator (+ - * /): ");
string op = Console.ReadLine()!;

Console.Write("Second number: ");
double b = double.Parse(Console.ReadLine()!);

// Pick the operation
double result;
switch (op)
{
    case "+": result = calc.Add(a, b); break;
    case "-": result = calc.Subtract(a, b); break;
    case "*": result = calc.Multiply(a, b); break;
    case "/": result = calc.Divide(a, b); break;
    default:
        Console.WriteLine("Unknown operator");
        return;
}

Console.WriteLine("Result: " + result);
