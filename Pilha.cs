using System;
using System.Collections.Generic;

class BrowserHistory
{
    private Stack<string> backStack = new Stack<string>();
    private Stack<string> forwardStack = new Stack<string>();
    private string current = null;

    public void Visitar(string url)
    {
        if (current != null)
            backStack.Push(current);

        current = url;
        forwardStack.Clear();
    }

    public void Voltar()
    {
        if (backStack.Count > 0)
        {
            forwardStack.Push(current);
            current = backStack.Pop();
        }
        else
        {
            Console.WriteLine("Não há páginas anteriores.");
        }
    }

    public void Avancar()
    {
        if (forwardStack.Count > 0)
        {
            backStack.Push(current);
            current = forwardStack.Pop();
        }
        else
        {
            Console.WriteLine("Não há páginas seguintes.");
        }
    }

    public void PaginaAtual()
    {
        Console.WriteLine("Página atual: " + current);
    }
}

class Program
{
    static void Main()
    {
        var nav = new BrowserHistory();
        while (true)
        {
            Console.WriteLine("\n1- Visitar | 2- Voltar | 3- Avançar | 4- Atual | 0- Sair");
            string opc = Console.ReadLine();

            if (opc == "0") break;
            switch (opc)
            {
                case "1":
                    Console.Write("Digite a URL: ");
                    string url = Console.ReadLine();
                    nav.Visitar(url);
                    break;
                case "2": nav.Voltar(); break;
                case "3": nav.Avancar(); break;
                case "4": nav.PaginaAtual(); break;
            }
        }
    }
}
