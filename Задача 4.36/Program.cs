
Console.Write("Введите четырёхзначное число: ");
double m = Convert.ToDouble(Console.ReadLine());

double i;
i = m / 1000;
double s = Math.Round(i, 0);
double o;
o = m / 100;
double f = Math.Round(o, 0) % 10;
double u;
u = m / 10;
double g = Math.Round(u, 0) % 10;
double x;
x = m % 10;
double b = Math.Round(x, 0);

double h;
h = b % 2;

if (h == 0)
{
    Console.WriteLine($"Последняя цифра чётная.");
}
else if (h != 0)
{
    Console.WriteLine($"Последняя цифра нечётная.");
}
else 
{
    Console.WriteLine($"Ы.");
}