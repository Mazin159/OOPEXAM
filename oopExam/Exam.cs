using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopExam
{
    public abstract class Exam
    {
        public int _NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }
        public int _Time { get; set; }
        protected Exam()
        {
        }

        protected Exam(int time, int NumberOfQuestions)
        {
            _Time = time;
            _NumberOfQuestions = NumberOfQuestions;
        }


        public abstract void ShowExam();
        public abstract void CreateListOfQuestions();

    }
}
