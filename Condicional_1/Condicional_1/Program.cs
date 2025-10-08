internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese primer número: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese segundo número: ");
        int num2 = int.Parse(Console.ReadLine());

        if (num1 > num2)
        {
            int suma = num1 + num2;
            int diferencia = num1 - num2;
            Console.WriteLine($"Suma: {suma}, Diferencia: {diferencia}");
        }
        else
        {
            int producto = num1 * num2;

            if (num2 != 0)
            {
                double division = (double)num1 / num2;
                Console.WriteLine($"Producto: {producto}, División: {division}");
            }
            else
            {
                Console.WriteLine($"Producto: {producto}, NO se puede dividir por cero");
            }
        }
    }
}