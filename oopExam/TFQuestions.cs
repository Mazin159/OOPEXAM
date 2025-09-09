using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopExam
{
    public class TFQuestions : Question
    {
        public override string _QHeader => $"True Or False Question";

        public TFQuestions()
        {
            Answers = new Answer[2];
            Answers[0] = new Answer(1, "True");
            Answers[1] = new Answer(2, "False");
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
            while (!Flag && Mark>0);
            _Mark = Mark;
            int RightAnswerId;
            do
            {
                Console.WriteLine("Please Enter (1 for true  2 for false) ");
                Flag = int.TryParse(Console.ReadLine(), out RightAnswerId);
            }
            while (!Flag && RightAnswerId is 1 or 2);
            _RightAnswer._Id = RightAnswerId;   
            _RightAnswer._Text = Answers[RightAnswerId-1]._Text;
            Console.Clear();    


        }
    }
}
