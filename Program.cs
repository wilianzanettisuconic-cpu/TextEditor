using System;
using System.IO;

namespace TextEditor
{
        class Program
    {
        static void Main(String [] args)
    {
        Menu ();
    }
    static void Menu()
    {
        Console.Clear();
        Console.WriteLine("O que você deseja fazer?");
        Console.WriteLine("1 - abrir arquivo");
        Console.WriteLine("2 - criar novo arquivo");
        Console.WriteLine("0 - sair");
        short option = short.Parse(Console.ReadLine());

            switch (option)
            {
                case 0 : System.Environment.Exit(0);break;
                case 1 : abrir(); break;
                case 2 : editar(); break;
                default: Menu(); break;
            }
    }
    
    static void abrir(){}

        static void editar(){
            Console.Clear();
            Console.WriteLine("Digite seu texto abaixo(ESC para sair)");
            Console.WriteLine("--------------------------------------");   
            string text = "";

            do
            {
                text += Console.ReadLine();
                text += Environment.NewLine;
            }

            while(Console.ReadKey().Key != ConsoleKey.Escape);

            salvar(text);
}
   
       static void salvar(string text)
        {
            Console.Clear();
            Console.WriteLine("Qual caminho para salvar o arquivo?");
            var patch = Console.ReadLine();

            using (var file = new StreamWriter(patch))
            {
                file.Write(text);

                Console.WriteLine($"Arquivo {patch} Salvo com sucesso!");
                Console.ReadLine();
                Menu();

            }
        } }
}