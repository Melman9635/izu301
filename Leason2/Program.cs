using Leason2;

Console.WriteLine("Заполните длину массива");

var array = new int [int.Parse (Console.ReadLine())];

for (int elm = 0; elm < array.Length; elm++)
{
    Console.Write($"Заполните число {elm+1}: ");
    array[elm] = int.Parse (Console.ReadLine());
}

HMath _clsmath = new HMath();

Console.WriteLine($"Факториал равен = {_clsmath.factorial(array[0])}");
Console.WriteLine($"Сумма чисел = {_clsmath.Sum(array)}");
Console.WriteLine($"Максимальное число = {_clsmath.Max(array)}");
Console.WriteLine($"Минимальное число = {_clsmath.Min(array)}");