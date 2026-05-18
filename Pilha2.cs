using System;
using System.Collections.Generic;

class Program
{
    static Stack<int> OrdenarPilha(Stack<int> pilha)
    {
        Stack<int> aux = new Stack<int>();

        while (pilha.Count > 0)
        {
            int temp = pilha.Pop();

            while (aux.Count > 0 && aux.Peek() < temp)
            {
                pilha.Push(aux.Pop());
            }

            aux.Push(temp);
        }

        return aux;
    }

    static void Main()
    {
        Stack<int> pilha = new Stack<int>();

        Console.WriteLine("Digite números inteiros (ENTER vazio para parar):");
        while (true)
        {
            string entrada = Console.ReadLine();
            if (string.IsNullOrEmpty(entrada)) break;
            pilha.Push(int.Parse(entrada));
        }

        Stack<int> ordenada = OrdenarPilha(pilha);
        Console.WriteLine("Ordenada (menor no topo): " + string.Join(", ", ordenada));
    }
}
