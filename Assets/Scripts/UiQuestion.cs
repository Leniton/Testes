#nullable enable
using System;
using UnityEngine.UIElements;

namespace Form
{
    public class UiQuestion : VisualElement
    {
        public Question question;
        public event Action onAnswer; 
        
        public UiQuestion(Question question, Func<UiAnswer> answerTemplate = null, Action<UiQuestion> setup = null)
        {
            this.question = question;
        }
    }
}