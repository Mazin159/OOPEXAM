using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopExam
{
    public class Answer
    {
        public Answer()
        {
        }

        public Answer(int id, string text)
        {
            _Id = id;
            _Text = text;
        }

        public int _Id { get; set; } 
        public string _Text { get; set; }

        public override string ToString() {
            return $"Ans({_Id}): {_Text} ";   
        }

    }
}
