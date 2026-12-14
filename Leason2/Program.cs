using Leason2;

Console.WriteLine("Заполните длину массива");

var count = Convert.ToInt32(Console.ReadLine());
var array = new int [count];

for (int elm = 0; elm < Convert.ToInt32(count); elm++)
{
    Console.Write($"Заполните число {elm+1}: ");
    array[elm] = Convert.ToInt32(Console.ReadLine());
}
       
HMath _clsmath = new HMath();

Console.WriteLine($"Факториал равен = {_clsmath.factorial(array[0])}");
Console.WriteLine($"Сумма чисел = {_clsmath.Sum(array)}");
Console.WriteLine($"Максимальное число = {_clsmath.Max(array)}");
Console.WriteLine($"Минимальное число = {_clsmath.Min(array)}");