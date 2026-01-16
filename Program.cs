
using System;
using System.Collections.Generic;
using static task_5.Question;
using static task_5.Question.ChooseOneQuestion;

namespace task_5
{
    public enum QuestionLevel
    {
        Easy,
        Medium,
        Hard
    }

    public abstract class Question
    {
        public string Header { get; set; }
        public int Marks { get; set; }
        public QuestionLevel Level { get; set; }

        public Question(string header, int marks, QuestionLevel level)
        {
            Header = header;
            Marks = marks;
            Level = level;
        }
        public class TrueFalseQuestion : Question
        {
            public string CorrectAnswer { get; set; }

            public TrueFalseQuestion(string header, int marks, QuestionLevel level, string correctAnswer)
                : base(header, marks, level)
            {
                CorrectAnswer = correctAnswer;
            }

            public override void Display()
            {
                Console.WriteLine($"{Header} \t Marks: {Marks}");
               
                Console.WriteLine("1. True \t 2. False");
            }

            public override bool CheckAnswer(string answer)
            {
                return answer == CorrectAnswer;
            }
        }
        public class ChooseOneQuestion : Question
        {
            public List<string> Choices { get; set; }
            public string CorrectChoice { get; set; }

            public ChooseOneQuestion(string header, int marks, QuestionLevel level, List<string> choices, string correctChoice)
                : base(header, marks, level)
            {
                Choices = choices;
                CorrectChoice = correctChoice;
            }

            public override void Display()
            {
                Console.WriteLine($"{Header} \t Marks: {Marks}");
          
                for (int i = 0; i < Choices.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {Choices[i]}");
                }
            }
            public class MultipleChoiceQuestion : Question
            {
                public List<string> Choices { get; set; }
                public string CorrectChoices { get; set; }

                public MultipleChoiceQuestion(string header, int marks, QuestionLevel level, List<string> choices, string correctChoices)
                    : base(header, marks, level)
                {
                    Choices = choices;
                    CorrectChoices = correctChoices;
                }

                public override void Display()
                {
                    Console.WriteLine($"{Header} \t Marks: {Marks}");
             
                    for (int i = 0; i < Choices.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {Choices[i]}");
                    }
                    Console.WriteLine("(Choose all correct answers, e.g., 1,3)");
                }

                public override bool CheckAnswer(string answer)
                {
                   
                    return answer.Trim() == CorrectChoices.Trim();
                }
            }
            public override bool CheckAnswer(string answer)
            {
                return answer == CorrectChoice;
            }
        }
        public abstract void Display();
        public abstract bool CheckAnswer(string answer);
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Question> QuestionBank = new List<Question>();
            int mode = 0;
            do
            {
                Console.WriteLine("\n--- Main Menu ---");
                Console.WriteLine("1- Doctor Mode");
                Console.WriteLine("2- Student Mode");
                Console.WriteLine("3- Exit");
                Console.WriteLine("Choice: ");
                if (!int.TryParse(Console.ReadLine(), out mode)) continue;

                if (mode == 1)
                {
                    Console.Write("Number of questions: ");
                    int count = int.Parse(Console.ReadLine());

                    for (int i = 1; i <= count; i++)
                    {
                        Console.WriteLine($"\nQuestion {i}:");
                        Console.Write("Type (1:true/false, 2:choose One, 3:Multiple chois): ");
                        int type = int.Parse(Console.ReadLine());

                        Console.Write("Level (0:Easy, 1:Medium, 2:Hard): ");
                        QuestionLevel lvl = (QuestionLevel)int.Parse(Console.ReadLine());

                        Console.Write("Enter Question: "); 
                        string h = Console.ReadLine();

                        Console.Write("Marks: ");
                        int m = int.Parse(Console.ReadLine());

                        switch (type)
                        {
                            case 1:
                                Console.Write("Correct (true/false): ");
                                QuestionBank.Add(new TrueFalseQuestion(h, m, lvl, Console.ReadLine()));
                                break;
                            case 2:
                                List<string> c2 = new List<string>();
                                for (int j = 1; j <= 4; j++) { Console.Write($"Choice {j}: "); c2.Add(Console.ReadLine()); }
                                Console.Write("Correct Choice (1-4): ");
                                QuestionBank.Add(new ChooseOneQuestion(h, m, lvl, c2, Console.ReadLine()));
                                break;
                            case 3:
                                List<string> c3 = new List<string>();
                                for (int j = 1; j <= 4; j++) { Console.Write($"Choice {j}: "); c3.Add(Console.ReadLine()); }
                                Console.Write("Correct (e.g. 1,3): ");
                                QuestionBank.Add(new MultipleChoiceQuestion(h, m, lvl, c3, Console.ReadLine()));
                                break;
                        }
                    }
                }
                else if (mode == 2)
                {
                    if (QuestionBank.Count == 0) { Console.WriteLine("No questions!"); continue; }

                    Console.WriteLine("\n1- Practical Exam (1 Question), 2- Final Exam (All)");
                    int examType = int.Parse(Console.ReadLine());

                    int totalScore = 0, maxScore = 0;
                    int limit = (examType == 1) ? 1 : QuestionBank.Count;

                    for (int i = 0; i < limit; i++)
                    {
                        QuestionBank[i].Display();
                        Console.Write("Answer: ");
                        if (QuestionBank[i].CheckAnswer(Console.ReadLine()))
                        {
                            Console.WriteLine("Correct!");
                            totalScore += QuestionBank[i].Marks;
                        }
                        else Console.WriteLine("Wrong!");

                        maxScore += QuestionBank[i].Marks;
                    }
                    Console.WriteLine($"\nRESULT: {totalScore} / {maxScore}");
                }
            } while (mode != 3);
        }
    }
  }

