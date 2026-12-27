using System.Collections.Generic;

namespace Form
{
    public class Answer
    {
        public string text;
        public int result;

        public Answer(string text, int result)
        {
            this.text = text;
            this.result = result;
        }
    }
    public class Question
    {
        public string text;//question
        public List<Answer> options;
        public bool multiAnswer;

        public Question(string text, params Answer[] options)
        {
            this.text = text;
            this.options = new List<Answer>(options);
        }
        
        public Answer GetAnswer(int id) => options[id];
    }
    public class Form
    {
        public string name;
        public List<Question> questions;
        public List<(int q, int a)> responses;
    }
}