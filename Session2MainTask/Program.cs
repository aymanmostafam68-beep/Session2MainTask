bool flag = true;
List<int> List2 = new List<int>();

do
{
    Console.WriteLine("Welcome to the number list application");
    Console.WriteLine("Please select from the following options:");
    Console.WriteLine();
    List<string> list = new List<string>();

    list.Add("P - Print numbers");
    list.Add("A - Add a number");
    list.Add("M - Display the Average & Sum of the numbers");
    list.Add("S - Display the smallest number");
    list.Add("L - Display the largest number");
    list.Add("O - Order number by ' ASC ' or ' DESC '");
    list.Add("F - find a number");
    list.Add("C - Clear the whole list");
    list.Add("Q - Quit");
    list.TrimExcess();
    for (int i = 0; i < list.Count; i++)
    {
        Console.WriteLine(list[i]);
    }
    Console.WriteLine();
    Console.WriteLine("Enter your choice: ");
    Console.WriteLine();

    char SelectedItem = char.ToUpper(Console.ReadKey().KeyChar);
    Console.WriteLine();


    switch (SelectedItem)
    {

        case 'P':
            Console.WriteLine("You have selected Print numbers");
            if (List2.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("------------------------");
                Console.WriteLine("[] - the list is empty");
                Console.WriteLine("------------------------");
                Console.ForegroundColor = ConsoleColor.White;

            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[{string.Join(" ", List2)}]");
                Console.ForegroundColor = ConsoleColor.White;
            }


            break;


        case 'A':
            Console.WriteLine("You have selected Add a number");
            Console.WriteLine("Enter an integer numbers Split by ' ' to add to the list: ");
            string[] num = Console.ReadLine().ToString().Split(" ");
            int x = 0;
            for (int i = 0; i < num.Length; i++)
            {
                bool exists = false;
                for (int j = 0; j < List2.Count; j++)
                {
                    if (Convert.ToInt32(num[i]) == List2[j])
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    List2.Add(Convert.ToInt32(num[i]));
                    x++;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{num[i]} is already exist");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("------------------------");

            Console.WriteLine($"{x} number(s) added");
            Console.WriteLine($"Count Numbers in list is {List2.Count}");
            Console.WriteLine("------------------------");
            Console.ForegroundColor = ConsoleColor.White;



            //for(int i = 0; i < num.Length; i++)
            //{

            //    for (int j = 1; j < List2.Count; j++)
            //    {
            //        if (Convert.ToInt32(num[i]) == List2[j])
            //        {
            //            Console.WriteLine($"{num[i]} is already exist");
            //            continue;
            //        }
            //        else
            //        {

            //        }
            //    }
            //    List2.Add(Convert.ToInt32(num[i]));


            //}



            break;

        case 'M':
            Console.WriteLine("You have selected Display Average & sum  of the numbers");
            // sum / count
            if (List2.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("------------------------");
                Console.WriteLine("list is empty");
                Console.WriteLine("------------------------");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                double sum = 0;
                string numbers ="";
                for (int i = 0; i < List2.Count; i++)
                {
                    sum += List2[i];
                    numbers += $"{List2[i].ToString()}" + "+";

                }
                double average = sum / List2.Count;
                numbers = numbers.TrimEnd('+');

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("------------------------");
                Console.WriteLine($"The average is {average}");
                Console.WriteLine($"Sum of {numbers} is {sum} and Average is {average}");

                Console.WriteLine("------------------------");
                Console.ForegroundColor = ConsoleColor.White;
            }

            break;

        case 'O':
            Console.WriteLine("You have selected to Order the list");
            Console.WriteLine("Type ' A ' for Asc or ' D ' for Desc Order");
            char order = char.ToUpper(Console.ReadKey().KeyChar);
            Console.WriteLine();
            if (List2.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("------------------------");
                Console.WriteLine("[] - the list is empty");
                Console.WriteLine("------------------------");
                Console.ForegroundColor = ConsoleColor.White;
                break;
            }
            switch (order)
            {
                case 'A':
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("------------------------");

                    for (int i = 0; i < List2.Count; i++)
                    {
                        for (int j = i; j < List2.Count; j++)
                        {
                            if (List2[i] > List2[j]) //9>2
                            {
                                int temp = List2[i]; //9
                                List2[i] = List2[j]; //2
                                List2[j] = temp; //9
                            }
                        }
                        Console.WriteLine(List2[i]);

                    }
                    Console.WriteLine("------------------------");

                    Console.ForegroundColor = ConsoleColor.White;

                    break;
                case 'D':
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("------------------------");

                    for (int i = 0; i < List2.Count; i++)
                    {
                        for (int j = i; j < List2.Count; j++)
                        {
                            if (List2[i] < List2[j]) //2<9
                            {
                                int temp = List2[i]; //2
                                List2[i] = List2[j]; //9
                                List2[j] = temp; //2
                            }
                        }
                        Console.WriteLine(List2[i]);
                    }
                    Console.WriteLine("------------------------");

                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                default:
                    Console.WriteLine("------------------------");

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid selection...");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("------------------------");

                    break;
            }


            break;

        case 'S':
            Console.WriteLine("You have selected Display the smallest number");
            // find the smallest number in the list without using LINQ or built-in functions
            if (List2.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("------------------------");
                Console.WriteLine("list is empty");
                Console.WriteLine("------------------------");

                Console.ForegroundColor = ConsoleColor.White;

            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;

                int smallest = List2[0];
                for (int i = 0; i < List2.Count; i++)
                {
                    if (List2[i] < smallest)
                    {
                        smallest = List2[i];
                    }
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("------------------------");
                Console.WriteLine($"The smallest number is {smallest}");
                Console.WriteLine("------------------------");
                Console.ForegroundColor = ConsoleColor.White;

                Console.ForegroundColor = ConsoleColor.White;

            }
            break;

        case 'L':
            Console.WriteLine("You have selected Display the largest number");
            if (List2.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("------------------------");
                Console.WriteLine("list is empty");
                Console.WriteLine("------------------------");

                Console.ForegroundColor = ConsoleColor.White;

            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;

                int largest = List2[0];
                for (int i = 0; i < List2.Count; i++)
                {
                    if (List2[i] > largest)
                    {
                        largest = List2[i];
                    }
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("------------------------");
                Console.WriteLine($"The largest number is {largest}");
                Console.WriteLine("------------------------");
                Console.ForegroundColor = ConsoleColor.White;

                Console.ForegroundColor = ConsoleColor.White;

            }
            break;

        case 'F':
            Console.WriteLine("You have selected find a number");
            Console.WriteLine("Enter an integer number to find in the list: ");
            int findNum = Convert.ToInt32(Console.ReadLine());
            if (List2.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("------------------------");
                Console.WriteLine("list is empty");
                Console.WriteLine("------------------------");

                Console.ForegroundColor = ConsoleColor.White;

            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;

                int find = 0;
                for (int i = 0; i < List2.Count; i++)
                {
                    if (List2[i] == findNum)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("------------------------");

                        Console.WriteLine($"the number is exist in the list in index {i}");
                        find = findNum;
                        Console.WriteLine("------------------------");

                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    }
                    else
                    {
                        find = 0;
                    }
                }
                if (find == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("------------------------");
                    Console.WriteLine("the number is not exist in the list");
                    Console.WriteLine("------------------------");
                    Console.ForegroundColor = ConsoleColor.White;
                }

            }


            break;

        case 'C':
            Console.WriteLine("You have selected Clear the whole list");
            Console.WriteLine("Are you sure you want to clear the list? (Y/N)");
            string confirm = Console.ReadLine().ToUpper();
            switch (confirm)
            {
                case "Y":
                    List2.Clear();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("------------------------");
                    Console.WriteLine("The list has been cleared");
                    Console.WriteLine("------------------------");
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case "N":
                    Console.ForegroundColor = ConsoleColor.Green;

                    Console.WriteLine("The list has not been cleared");
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;

                    Console.WriteLine("Invalid selection...");
                    Console.ForegroundColor = ConsoleColor.White;

                    break;
            }
            flag = true;
            break;

        case 'Q':
            Console.WriteLine("You have selected Quit");
            Console.WriteLine("Goodbye!");
            flag = false;

            break;

        default:
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("------------------------");
            Console.WriteLine("Unknown selection, please try again");

            Console.WriteLine("------------------------");
            Console.ForegroundColor = ConsoleColor.White;

            break;
    }



} while (flag);
