using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Queue_With_Array
{
    class Program
    {
        public class Queue
        {
            private int[] queue;
            private int front;
            private int rear;

            public Queue(int size = 50)
            {
                if (size > 0)
                    queue = new int[size];
                else
                    queue = new int[50];
                rear = -1;
                front = 0;
            }

            public void Add(int x)
            {
                if (rear == queue.Length - 1)
                    throw new IndexOutOfRangeException();
                queue[++rear] = x;
            }
            public void Print()
            {
                if (rear < front)
                    Console.WriteLine("Queue is Empty");
                else
                {
                    for (int i = front; i <= rear; i++)
                        Console.Write($"{queue[i]}\t");
                }
            }

            public int Remove()
            {
                if (rear < front)
                    throw new IndexOutOfRangeException();
                return queue[front++];
            }

            public bool IsEmpty => rear < front;
            public int Front => queue[front];
        }
        static void Main(string[] args)
        {
            Queue queue = new Queue();
            string input;
            while (true)
            {
                Console.Write("1. Add\n2. Remove\n3. Show all\n4. Is empty ?\n5. Exit\n");
                input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        {
                            Console.Clear();
                            Console.WriteLine("Enter your item. (for end enter 'exit')");
                            do
                            {
                                Console.WriteLine();
                                input = Console.ReadLine();
                                if (input == "exit")
                                {
                                    Console.WriteLine("Queue status : \b");
                                    queue.Print();
                                    break;
                                }
                                else
                                {
                                    try
                                    {
                                        queue.Add(int.Parse(input));
                                        Console.WriteLine("Queue status : \b");
                                        queue.Print();
                                    }
                                    catch (IndexOutOfRangeException)
                                    {
                                        Console.WriteLine("Queue is full .");
                                        break;
                                    }
                                }
                            } while (input != "exit");
                            Console.WriteLine("\nEnter any thing to continue ...");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }
                    case "2":
                        {
                            Console.Clear();
                            Console.WriteLine("Queue status : \n");
                            queue.Print();
                            Console.Write("\nIf you want to delete enter 1 else enter -1 :");
                            do
                            {
                                Console.WriteLine();
                                input = Console.ReadLine();
                                if (input == "-1")
                                {
                                    Console.WriteLine("Queue status : \n");
                                    queue.Print();
                                    break;
                                }
                                else if (input == "1")
                                {
                                    if (!queue.IsEmpty)
                                    {
                                        queue.Remove();
                                        Console.WriteLine("Queue status : \n");
                                        queue.Print();
                                    }
                                    else
                                    {
                                        Console.WriteLine("Queue is empty");
                                        break;
                                    }
                                }
                            } while (input != "-1");
                            Console.WriteLine("\nEnter any thing to continue ...");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }
                    case "3":
                        {
                            Console.Clear();
                            queue.Print();
                            Console.WriteLine("\nEnter any thing to continue ...");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }
                    case "4":
                        {
                            Console.Clear();
                            if(queue.IsEmpty)
                                Console.WriteLine("Queue is empty");
                            else
                            {
                                Console.WriteLine("Queue is not empty.\nQueue status :\n");
                                queue.Print();
                            }
                            Console.WriteLine("\nEnter any thing to continue ...");
                            Console.ReadKey();
                            Console.Clear();
                                break;
                        }
                    case "5":
                        {
                            Console.Clear();
                            Console.WriteLine("Happy to see you ...\nEnter any thing to end.");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Invalid value ...");
                            return;
                        }
                }
            }
        }
    }
}
