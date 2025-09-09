using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopExam
{
    public abstract class Question
    {
        public abstract string _QHeader {  get; }   
        public string _QBody { get; set; }
        public int _Mark {  get; set; }
        public Answer[] Answers { get; set; }
        public Answer _RightAnswer { get; set; }
        public Answer _UserAnswer { get; set; }

        public Question()
        {
            _RightAnswer = new Answer();
            _UserAnswer = new Answer();
        }

        public abstract void AddQuestions();

        public override string ToString()
        {
            return $"-[{_QHeader}] Mark : {_Mark}-\n{_QBody}";
        }

    }
}
