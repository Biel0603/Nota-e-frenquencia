internal class Program
{
    private static void Main(string[] args)
    {
        double salario, horasextras;

        Console.WriteLine("O valor do salario: ");
        salario = int.Parse(Console.ReadLine());

        Console.WriteLine("O valor das horas extras trabalhadas: ");
        horasextras = int.Parse(Console.ReadLine());

        if (horasextras >= 1 && horasextras <= 10)
        {
            salario = salario + (horasextras * 0.01 * salario);
        }
        else if (horasextras >= 11 && horasextras <= 20)
        {
            salario = salario + (horasextras * 0.02 * salario);
        }
        else if (horasextras > 20)
        {
            salario = salario + (horasextras * 0.03 * salario);
        }

        Console.WriteLine("O valor do salario com as horas extras e de " + salario);
        


    }
}
