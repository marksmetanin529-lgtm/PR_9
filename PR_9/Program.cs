//*****************************************************************************
//* Практическая работа № 9
//* Выполнил: Сметанин М.В., группа 2-ИСП
//* Задание: составить программу работы алгоритма обработки одномерного массива
//*****************************************************************************
using System;

namespace PR_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Практическая работа № 9";
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
            Console.WriteLine("Здравствуйте!");
            string answer;
            do
            {
                try
                {
                    const int m = 10; 
                    int[] A = new int[m]; 
                    Random r = new Random(); 
                    int prod = 1; 
                    int i = 0;
                    for (i = 0; i < A.Length; i++)
                    {
                        A[i] = r.Next(-10, 16); 
                    }

                    Console.WriteLine("Сформированный массив:");
                    for (i = 0; i < A.Length; i++)
                    {
                        Console.WriteLine("Элемент массива A[" + i + "]: " + A[i]);
                    }

                    for (i = 0; i < A.Length; i++)
                    {
                        if ((i + 1) % 2 == 0) 
                        {
                            prod *= A[i]; 
                        }
                    }
                    Console.WriteLine("Произведение элементов на четных местах = " + prod);
                }
                catch (IndexOutOfRangeException IOREx)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так. {IOREx.Message}");
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так. {ex.Message}");
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                Console.Write("Повторить программу? (1 - да, любая другая клавиша - нет): ");
                answer = Console.ReadLine();
            } while (answer == "1");
            Console.ReadKey();
        }
    }
}
