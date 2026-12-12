using System.Collections.Generic;

namespace Form
{
    public class Answer
    {
        public string text;
        public int result;
    }
    public class Question
    {
        public string text;//question
        public List<Answer> options;
        public bool multiAnswer;
        
        public Answer GetAnswer(int id) => options[id];
    }
    public class Form
    {
        public string name;
        public List<Question> questions;
        public List<(int q, int a)> responses;
    }
}