void Calculadora()
{
    Console.Write("Digite o primeiro número: ");
    int numero1 = int.Parse(Console.ReadLine());

    Console.Write("Digite o segundo número número: ");
    int numero2 = int.Parse(Console.ReadLine());

    int codOperacao = 0; 

    while (codOperacao < 1 || codOperacao > 4)
    {
        Console.Write("Digite o código da conta desejada: \n1 - Soma \n2 - subtração \n3 - Multiplicação \n4 - Divisão \nEscolha: ");
        codOperacao = int.Parse(Console.ReadLine());

        if (codOperacao < 1 || codOperacao > 4)
            Console.WriteLine("\nOpção invalida");
    }    

    switch (codOperacao)
    {
        case 1:
            Soma(numero1, numero2);
            break;
        case 2:
            Subtracao(numero1, numero2);
            break;
        case 3:
            Multiplicacao(numero1, numero2);
            break;
        case 4:
            Divisao(numero1, numero2);
            break;
    }

    int reiniciaPrograma = 10;
    while (reiniciaPrograma > 2 || reiniciaPrograma < 1)
    {
        Console.Write("\nQuer fazer outro cálculo: \n1 - Sim \n2 - Não \nDigite o código: ");
        reiniciaPrograma = int.Parse(Console.ReadLine());

        if (reiniciaPrograma == 2)
        {
            Console.WriteLine("Até a próxima!!");
        }
        else if (reiniciaPrograma == 1)
        {
            Console.Clear();
            Calculadora();
        }
    }
    

}

void Soma(int n1, int n2)
{
    int resultado = n1 + n2;
    ApresentaResultado(n1, n2, "+", resultado);
}
void Subtracao(int n1, int n2)
{
    int resultado = n1 - n2;
    ApresentaResultado(n1, n2, "-", resultado);
}
void Multiplicacao(int n1, int n2)
{
    int resultado = 0;

    for(int i = 0; i < n2; i++)
    {
        resultado += n1;
    }
    ApresentaResultado(n1, n2, "X", resultado);
}

void Divisao(int n1, int n2)
{

    int resultado = 0;
    int n1Original= n1;

    if (n2 == 0)
    {
        Console.WriteLine("\nNão é possivel dividir por 0");
    }
    else
    {
        while (true)
        {            
            if (n1 - n2 < 0)
                break;
            if (n1 <= 0)
                break;

            n1 -= n2;
            resultado += 1;
        }
        ApresentaResultado(n1Original, n2, "/", resultado);
    } 
}

void ApresentaResultado(int n1, int n2, string operacao, int resultado)
{
    Console.WriteLine($"\n{n1} {operacao} {n2} = {resultado}");
}

Calculadora();