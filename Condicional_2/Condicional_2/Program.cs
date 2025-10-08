internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese primera nota: ");
        double nota1 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese segunda nota: ");
        double nota2 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese tercera nota: ");
        double nota3 = double.Parse(Console.ReadLine());

        double promedio = (nota1 + nota2 + nota3) / 3;
        Console.WriteLine($"Promedio: {promedio}");

        if (promedio >= 7)
        {
            Console.WriteLine("Promocionado");
        }
    }
}