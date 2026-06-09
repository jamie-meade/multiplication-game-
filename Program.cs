try
{
    int score = 0;
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine("Today we are playing a multiplication game \n\nYou will be given 10 questions and be scored at the end. ");

    for (int i = 0; i < 10; i++)
    {
        Random rand = new Random();
        int RandomNumber1 = rand.Next(1, 11);
        int RandomNumber2 = rand.Next(1, 11);

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("\nThe next question is " + RandomNumber1 + " X " + RandomNumber2 + " \n\n Input your answer now: ");

        int Answer = RandomNumber1 * RandomNumber2;
        int StudentAnswer = int.Parse(Console.ReadLine());

        while (StudentAnswer is < 1 or > 100)
        {
            Console.WriteLine("Make sure your answer is between 1 and 100. \n Please try again: ");
            StudentAnswer = int.Parse(Console.ReadLine());
        }

        if (Answer == StudentAnswer)
        {
            score++;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n Well done, You are correct!");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("That’s not the right answer. Take another look and see if you can spot the mistake.");
        }
    }

    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine(" \n All done! You scored " + score + " out of 10. \n Have another go and try and beat your score!");
    Console.ForegroundColor = ConsoleColor.Black;
}
catch
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("There was an error maybe try again. Make sure you input a number between 1 and 100.");
    Console.ForegroundColor = ConsoleColor.Black;
}// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
