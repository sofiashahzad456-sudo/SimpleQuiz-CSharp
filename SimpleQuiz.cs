using System;

class SimpleQuiz
{
    static void Main()
    {
        string[] questions = {
            "What is the capital of France? (a) Paris (b) London (c) Rome",
            "2 + 2 = ? (a) 3 (b) 4 (c) 5",
            "Which planet is known as Red Planet? (a) Mars (b) Earth (c) Venus"
        };

        char[] answers = { 'a', 'b', 'a' };
        int score = 0;

        for (int i = 0; i < questions.Length; i++)
        {
            Console.WriteLine(questions[i]);
            char userAnswer = Char.ToLower(Console.ReadLine()[0]);

            if (userAnswer == answers[i])
            {
                Console.WriteLine("Correct!");
                score++;
            }
            else
            {
                Console.WriteLine("Wrong!");
            }
            Console.WriteLine();
        }

        Console.WriteLine($"Quiz over! Your score: {score}/{questions.Length}");
        Console.WriteLine("Press Enter to exit...");
        Console.ReadLine();
    }
}