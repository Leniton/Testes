using System.Collections.Generic;
using UI.Utils;
using UI.Utils.Builder;
using UnityEngine.UIElements;

namespace Form
{
    public class OptionQuestion : Question<int>
    {
        public List<string> answers { get; protected set; }
        
        private ToggleButtonGroup toggleGroup;
        
        public OptionQuestion(bool shuffleOptions = false, params string[] options)
        {
            Add(toggleGroup = new ToggleButtonGroup());
            toggleGroup.contentContainer.FlexDirection(FlexDirection.Column);
            answers =  new List<string>(options.Length);
            foreach (var option in options)
                AddAnswer(option);
            if (shuffleOptions) Shuffle();
        }

        private void AddAnswer(string answer)
        {
            answers.Add(answer);
            toggleGroup.Add(new Button()
                .Text(answer));
        }

        private void Shuffle()
        {
            
        }
    }
}