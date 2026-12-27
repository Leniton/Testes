#nullable enable
using System;
using System.Collections.Generic;
using UI.Utils;
using UI.Utils.Builder;
using UnityEngine.UIElements;

namespace Form
{
    public class UiQuestion : VisualElement
    {
        public Question question;
        public event Action onAnswer = null!; 
        
        private ToggleButtonGroup toggleGroup;
        
        public UiQuestion(Question question, Func<UiAnswer> answerTemplate = null!, Action<UiQuestion> setup = null!)
        {
            this.question = question;
            Add(toggleGroup = new ToggleButtonGroup());
            toggleGroup.contentContainer.FlexDirection(FlexDirection.Column);
            foreach (var option in question.options)
                AddAnswer(option);
        }
        private void AddAnswer(Answer answer)
        {
            if (answer == null) return;
            toggleGroup.Add(new Button()
                .Text(answer.text));
        }

        private void Shuffle()
        {
            
        }
    }
}