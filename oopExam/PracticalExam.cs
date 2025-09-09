using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopExam
{
    public class PracticalExam : Exam
    {
        public PracticalExam(int time, int numOfQuestions) : base(time, numOfQuestions) { }

        public override void CreateListOfQuestions()
        {
            Questions = new MCQQuestion[_NumberOfQuestions];
            for (int i = 0; i < Questions.Length; i++)
            {
                Questions[i] = new MCQQuestion();
                Questions[i].AddQuestions();
            }
            Console.Clear();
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
                Console.WriteLine("-------------------------------");

                int UserAnswerId;
                do
                {
                    Console.WriteLine("Please Enter The Right Answer Id ");
                } while (!int.TryParse(Console.ReadLine(), out UserAnswerId) && (UserAnswerId is 1 or 2 or 3));
                question._UserAnswer._Id = UserAnswerId;
                question._UserAnswer._Text = question.Answers[UserAnswerId - 1]._Text;
            }
            Console.Clear();

            Console.WriteLine("Right Answers Of [Practical Exam] ");
            for (int i = 0; i < Questions.Length; i++)
            {
                Console.WriteLine($"{i + 1}: {Questions[i]._QBody}");
                Console.WriteLine($"Right Answer --> {Questions[i]._RightAnswer._Text}");
                Console.WriteLine("----------------------------------");
            }
        }
    }
}
