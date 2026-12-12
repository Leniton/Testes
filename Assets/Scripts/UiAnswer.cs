using UnityEngine.UIElements;

namespace Form
{
    public class UiAnswer : VisualElement
    {
        public Answer answer;
        
        public void Setup(Answer answer)
        {
            this.answer = answer;
            //ui stuff here
        }
    }
}