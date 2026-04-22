using System;
using System.Collections.Generic;
using System.Threading;



class Labirinto
{
    private const int limit = 10;

    static void mostrarLabirinto(char[,] array)
    {
        for (int i = 0; i < limit; i++)
        {
            Console.WriteLine();
            for (int j = 0; j < limit; j++)
            {
                Console.Write($" {array[i, j]} ");
            }
        }
        Console.WriteLine();
    }


    static void criarLabirinto(char[,] meuLab)
    {
        Random random = new Random();
        for (int i = 0; i < limit; i++)
        {
            for (int j = 0; j < limit; j++)
            {
                meuLab[i, j] = random.Next(4) == 1 ? '|' : '.';
            }
        }

        for (int i = 0; i < limit; i++)
        {
            meuLab[0, i] = '*';
            meuLab[limit - 1, i] = '*';
            meuLab[i, 0] = '*';
            meuLab[i, limit - 1] = '*';
        }
        int x = random.Next(1, limit - 1);
        int y = random.Next(1, limit - 1);

        meuLab[x, y] = 'Q';
    }




    static void percorrerLabirinto(char[,] labirinto, int i, int j)
    {
        Stack<int> pilhaI = new Stack<int>();
        Stack<int> pilhaJ = new Stack<int>();

        while (true)
        {


            if (labirinto[i, j] == 'Q')

            {
                Console.WriteLine($"Achou o queijo, na linha {i} e coluna {j}");
                break;
            }

             
            labirinto[i, j] = 'v';


            
            if (labirinto[i, j + 1] == '.' || labirinto[i, j + 1] == 'Q')
            {
                pilhaI.Push(i);
                pilhaJ.Push(j);
                j++;
            }


            
            else if (labirinto[i + 1, j] == '.' || labirinto[i + 1, j] == 'Q')
            {
                pilhaI.Push(i);
                pilhaJ.Push(j);
                i++;
            }

            
            else if (labirinto[i, j - 1] == '.' || labirinto[i, j - 1] == 'Q')
            {
                pilhaI.Push(i);
                pilhaJ.Push(j);
                j--;
            }

            
            else if (labirinto[i - 1, j] == '.' || labirinto[i - 1, j] == 'Q')
            {
                pilhaI.Push(i);
                pilhaJ.Push(j);
                i--;
            }


           else
            {
                labirinto[i, j] = 'x';

                if (pilhaI.Count > 0)
                {
                    i = pilhaI.Pop();
                    j = pilhaJ.Pop();

                }


                else
                {
                    Console.WriteLine("O queijo não pode ser encontradado");
                    break;
                }
            }





            Thread.Sleep(300);
            Console.Clear();
            mostrarLabirinto(labirinto);

        }




    }

    static void Main(string[] args)
    {
        char[,] meuLabirinto = new char[limit, limit];
        int posX, posY;


        criarLabirinto(meuLabirinto);
        mostrarLabirinto(meuLabirinto);
        
        Console.WriteLine("\nPosições iniciais (linha e coluna):");
        posX = Convert.ToInt32(Console.ReadLine());
        posY = Convert.ToInt32(Console.ReadLine());

        percorrerLabirinto(meuLabirinto, posX, posY);
        Console.ReadKey();
    }
}