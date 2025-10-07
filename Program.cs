Console.WriteLine("Введите Рост в метрах:");
string firstInput = Console.ReadLine();
double firstNumber = Convert.ToDouble(firstInput);
Console.WriteLine("Введите вес в кг:");
string secondInput = Console.ReadLine();
double secondNumber = Convert.ToDouble(secondInput);
double quotient = firstNumber / secondNumber;
Console.WriteLine($"{firstNumber} / {secondNumber} = {quotient}");