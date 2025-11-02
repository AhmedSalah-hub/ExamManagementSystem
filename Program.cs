namespace ExamManagementSystem
{
    enum QuestionType { TrueFalse, ChooseOne }
    enum Difficulty { Easy, Hard }

    class Question
    {
        public string Text;
        public string[] Choices;
        public string CorrectAnswer;
        public QuestionType Type;
        public Difficulty Level;
        public int Points;
    }

    class Program
    {
        static void Main()
        {
            System.Collections.Generic.List<Question> questionBank = new();
            bool running = true;

            while (running)
            {
                System.Console.WriteLine("\n=== Exam Management System ===");
                System.Console.WriteLine("1 - Doctor/Admin Mode");
                System.Console.WriteLine("2 - Student Mode");
                System.Console.WriteLine("3 - Exit");
                System.Console.Write("==> ");
                char mainChoice = System.Console.ReadKey().KeyChar;
                System.Console.WriteLine();

                if (mainChoice == '1')
                {
                    System.Console.WriteLine("\n--- Doctor/Admin Mode ---");
                    System.Console.Write("Enter password (admin123): ");
                    string pass = System.Console.ReadLine();
                    if (pass != "admin123")
                    {
                        System.Console.WriteLine("Incorrect password!");
                        continue;
                    }

                    bool adminMode = true;
                    while (adminMode)
                    {
                        System.Console.WriteLine("\n1 - Add Question");
                        System.Console.WriteLine("2 - View All Questions");
                        System.Console.WriteLine("3 - Back");
                        System.Console.Write("==> ");
                        char adminChoice = System.Console.ReadKey().KeyChar;
                        System.Console.WriteLine();

                        if (adminChoice == '1')
                        {
                            Question q = new();
                            System.Console.Write("Enter question text: ");
                            q.Text = System.Console.ReadLine();

                            System.Console.WriteLine("Select question type: (1) True/False  (2) Choose One");
                            string typeChoice = System.Console.ReadLine();
                            q.Type = typeChoice == "1" ? QuestionType.TrueFalse : QuestionType.ChooseOne;

                            System.Console.WriteLine("Select difficulty: (1) Easy  (2) Hard");
                            string diff = System.Console.ReadLine();
                            q.Level = diff == "1" ? Difficulty.Easy : Difficulty.Hard;

                            System.Console.Write("Enter question points: ");
                            q.Points = System.Convert.ToInt32(System.Console.ReadLine());

                            if (q.Type == QuestionType.TrueFalse)
                            {
                                q.Choices = new string[] { "True", "False" };
                                System.Console.Write("Enter correct answer (True/False): ");
                                q.CorrectAnswer = System.Console.ReadLine();
                            }
                            else
                            {
                                System.Console.Write("How many choices (2-4): ");
                                int count = System.Convert.ToInt32(System.Console.ReadLine());
                                q.Choices = new string[count];
                                for (int i = 0; i < count; i++)
                                {
                                    System.Console.Write($"Choice {i + 1}: ");
                                    q.Choices[i] = System.Console.ReadLine();
                                }
                                System.Console.Write("Enter correct answer: ");
                                q.CorrectAnswer = System.Console.ReadLine();
                            }

                            questionBank.Add(q);
                            System.Console.WriteLine("Question added successfully!");
                        }
                        else if (adminChoice == '2')
                        {
                            if (questionBank.Count == 0)
                            {
                                System.Console.WriteLine("No questions added yet.");
                            }
                            else
                            {
                                System.Console.WriteLine("\n--- Question Bank ---");
                                for (int i = 0; i < questionBank.Count; i++)
                                {
                                    var q = questionBank[i];
                                    System.Console.WriteLine($"\n[{i + 1}] {q.Text}");
                                    for (int c = 0; c < q.Choices.Length; c++)
                                    {
                                        System.Console.WriteLine($"  - {q.Choices[c]}");
                                    }
                                    System.Console.WriteLine($"Answer: {q.CorrectAnswer}, {q.Level}, {q.Points} pts");
                                }
                            }
                        }
                        else if (adminChoice == '3')
                        {
                            adminMode = false;
                        }
                    }
                }

                else if (mainChoice == '2')
                {
                    if (questionBank.Count == 0)
                    {
                        System.Console.WriteLine("No questions available. Ask the doctor to add some first.");
                        continue;
                    }

                    System.Console.WriteLine("\n--- Student Mode ---");
                    System.Console.Write("Enter your name: ");
                    string studentName = System.Console.ReadLine();

                    System.Console.WriteLine("Select difficulty: (1) Easy  (2) Hard");
                    string diffChoice = System.Console.ReadLine();
                    Difficulty level = diffChoice == "1" ? Difficulty.Easy : Difficulty.Hard;

                    System.Collections.Generic.List<Question> selected = new();
                    foreach (var q in questionBank)
                    {
                        if (q.Level == level)
                            selected.Add(q);
                    }

                    if (selected.Count == 0)
                    {
                        System.Console.WriteLine("No questions found for that difficulty.");
                        continue;
                    }

                    int total = 0;
                    int score = 0;
                    System.Console.WriteLine($"\nStarting Exam for {studentName} ({level})");
                    for (int i = 0; i < selected.Count; i++)
                    {
                        var q = selected[i];
                        System.Console.WriteLine($"\nQuestion {i + 1}: {q.Text}");
                        for (int c = 0; c < q.Choices.Length; c++)
                            System.Console.WriteLine($"  - {q.Choices[c]}");

                        System.Console.Write("Your answer: ");
                        string ans = System.Console.ReadLine();

                        if (ans.Trim().ToLower() == q.CorrectAnswer.Trim().ToLower())
                            score += q.Points;

                        total += q.Points;
                    }

                    System.Console.WriteLine($"\nExam finished! You scored {score}/{total}");
                }

                else if (mainChoice == '3')
                {
                    running = false;
                    System.Console.WriteLine("Exiting system...");
                }
                else
                {
                    System.Console.WriteLine("Invalid choice!");
                }
            }
        }
    }
}
