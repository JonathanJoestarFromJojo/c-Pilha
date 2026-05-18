using System;
using System.Collections.Generic;

class Program
{
    static int Precedencia(string op)
    {
        if (op == "*" || op == "/") return 2;
        if (op == "+" || op == "-") return 1;
        return 0;
    }

    static void AplicarOperador(Stack<int> operandos, string operador)
    {
        int b = operandos.Pop();
        int a = operandos.Pop();

        switch (operador)
        {
            case "+": operandos.Push(a + b); break;
            case "-": operandos.Push(a - b); break;
            case "*": operandos.Push(a * b); break;
            case "/": operandos.Push(a / b); break;
        }
    }

    static int Calcular(string expressao)
    {
        string[] tokens = expressao.Split(' ');
        Stack<int> operandos = new Stack<int>();
        Stack<string> operadores = new Stack<string>();

        foreach (var token in tokens)
        {
            if (int.TryParse(token, out int num))
            {
                operandos.Push(num);
            }
            else
            {
                while (operadores.Count > 0 && Precedencia(operadores.Peek()) >= Precedencia(token))
                {
                    AplicarOperador(operandos, operadores.Pop());
                }
                operadores.Push(token);
            }
        }

        while (operadores.Count > 0)
        {
            AplicarOperador(operandos, operadores.Pop());
        }

        return operandos.Peek();
    }

    static void Main()
    {
        Console.WriteLine("Digite a expressão (tokens separados por espaço):");
        string exp = Console.ReadLine();
        Console.WriteLine($"{exp} = {Calcular(exp)}");
    }
}
