using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopExam
{
    public class MCQQuestion : Question
    {
        public override string _QHeader => $"MCQ Question";

        public MCQQuestion()
        {
            Answers = new Answer[3];
        }

        public override void AddQuestions()
        {
            Console.WriteLine(_QHeader);
            do
            {
                Console.WriteLine("Please Enter The Body Of The Question :");
                _QBody = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(_QBody));
            int Mark;
            bool Flag;

            do
            {
                Console.WriteLine("Please Enter Question Mark :");
                Flag = int.TryParse(Console.ReadLine(), out Mark);
            }
            while (!Flag && Mark > 0);
            _Mark = Mark;
            int RightAnswerId;
            Console.WriteLine("Choices of MCQ Questions ");
            for (int i = 0; i < Answers.Length; i++)
            {
                Answers[i] = new Answer() { _Id = i + 1 };
                do
                {
                    Console.WriteLine($"Please Enter Choice number {i + 1}");
                    Answers[i]._Text = Console.ReadLine();
                } while (string.IsNullOrWhiteSpace(Answers[i]._Text));
            }
            do
            {
                Console.WriteLine("Please Enter 1, 2, 3 for Right Answer");
            } while (!int.TryParse(Console.ReadLine(), out RightAnswerId) && (RightAnswerId is 1 or 2 or 3));

            _RightAnswer._Id = RightAnswerId;
            _RightAnswer._Text = Answers[RightAnswerId - 1]._Text;
            Console.Clear();
        }
    }
}
