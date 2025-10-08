internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingrese un número (1-99): ");
        int numero = int.Parse(Console.ReadLine());

        if (numero >= 10)
        {
            Console.WriteLine("El número tiene DOS dígitos");
        }
        else
        {
            Console.WriteLine("El número tiene UN dígito");
        }
    }
}