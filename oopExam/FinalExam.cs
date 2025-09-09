using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopExam
{
    public class FinalExam : Exam
    {
        public FinalExam(int Time, int NumOfQuestions) : base(Time, NumOfQuestions) { }

        public override void CreateListOfQuestions()
        {
            Questions = new Question[_NumberOfQuestions];
            for (int i = 0; i < Questions.Length; i++)
            {
                int choice;
                do
                {
                    Console.WriteLine("Please Enter Your Choice 1 For MCQ ,2 For T/F");
                } while (!int.TryParse(Console.ReadLine(), out choice) && (choice is 1 or 2));
                Console.WriteLine();
                if (choice == 1)
                {
                    Questions[i] = new MCQQuestion();
                    Questions[i].AddQuestions();
                }
                else
                {
                    Questions[i] = new TFQuestions();
                    Questions[i].AddQuestions();
                }
            }
        }

        public override void ShowExam()
        {
            foreach (var question in Questions)
            {
                Console.WriteLine(question);
                for (int i = 0; i < question.Answers.Length; i++)
                {
                    Console.WriteLine(question.Answers[i]);
                }

                int UserAnswerId;
                if (question?.GetType() == typeof(MCQQuestion))
                {
                   
                    do
                    {
                        Console.WriteLine("Please Enter The Right Answer Id");
                    } while (!int.TryParse(Console.ReadLine(), out UserAnswerId) && (UserAnswerId is 1 or 2 or 3));
                }
                else
                {
                    do
                    {
                        Console.WriteLine("Please Enter The Right Answer Id 1 For True , 2 For False ");
                    } while (!int.TryParse(Console.ReadLine(), out UserAnswerId) && (UserAnswerId is 1 or 2));
                }

                question._UserAnswer._Id = UserAnswerId;
                question._UserAnswer._Text = question.Answers[UserAnswerId - 1]._Text;
            }
            Console.Clear();
            int grade = 0, totalMarks = 0;
            for (int i = 0; i < Questions.Length; i++)
            {
                totalMarks += Questions[i]._Mark;
                if (Questions[i]._UserAnswer._Id == Questions[i]._RightAnswer._Id)
                    grade += Questions[i]._Mark;
                Console.WriteLine($"{i + 1}: {Questions[i]._QBody}");
                Console.WriteLine($"Your Answer --> {Questions[i]._UserAnswer._Text}");
                Console.WriteLine($"Right Answer --> {Questions[i]._RightAnswer._Text}");
                Console.WriteLine("********************************");
            }
            Console.WriteLine($"Your Grade Is {grade} out of {totalMarks}");

        }


    }
}
