using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopExam
{
    public class Subject
    {
        public int _Id { get; set; }
        public string _Name { get; set; }
        public Exam _SubjectExam { get; set; }

        public Subject()
        {
        }

        public Subject(int id, string name)
        {
            _Id = id;
            _Name = name;
        }

        public void CreateExam()
        {
            bool Flag;
            int ExamType;

            do
            {
                Console.WriteLine("Please Enter your Exam Type  [ (1) Practical  (2) For Final ] ");
                Flag = int.TryParse(Console.ReadLine(), out ExamType);

            } while (!Flag && (ExamType is 1 or 2));
            int Time;
            do
            {
                Console.WriteLine("Please Enter The Time OF Exam : ");
                Flag = int.TryParse(Console.ReadLine(), out Time);

            } while (!Flag && (Time > 0));
            int NumofQuestions;
            do
            {
                Console.WriteLine("Please Enter The Number of Questions for the Exam :");
                Flag = int.TryParse(Console.ReadLine(), out NumofQuestions);

            } while (!Flag && (NumofQuestions > 0));


            if (ExamType == 1)
            {
                _SubjectExam = new PracticalExam(Time, NumofQuestions);
            }
            else
            {
                _SubjectExam = new FinalExam(Time, NumofQuestions);
            }

            Console.Clear();
            _SubjectExam.CreateListOfQuestions();
        }

    }
}
