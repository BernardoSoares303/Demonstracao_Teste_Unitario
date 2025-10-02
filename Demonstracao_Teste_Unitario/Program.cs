public class Calculadora
{
    public int Somar(int a, int b)
    {
        return a + b;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Chama a função de teste
        RunTests();
    }

    static void RunTests()
    {
        // Teste: Somar 2 + 3
        Console.WriteLine("Iniciando os testes...");
        TestSomar();

        // Finaliza o programa
        Console.WriteLine("Pressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    static void TestSomar()
    {
        // Arrange
        var calculadora = new Calculadora();
        int num1 = 2;
        int num2 = 3;

        // Act
        int resultado = calculadora.Somar(num1, num2);

        // Assert
        if (resultado == 5)
        {
            Console.WriteLine("Teste passou: 2 + 3 = 5");
        }
        else
        {
            Console.WriteLine($"Teste falhou: Esperado 5, mas obteve {resultado}");
        }
    }
}