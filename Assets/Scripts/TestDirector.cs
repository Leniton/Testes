using UI.Utils;
using UnityEngine;
using UnityEngine.UIElements;

namespace Form
{
    public class TestDirector : IDirector
    {
        public Form Setup(VisualElement root)
        {
            //generate questions
            Question q = new Question("question",
                new Answer("1",1),
                new Answer("2",2),
                new Answer("3",3));
            //generate ui
            VisualElement container;
            root.Add(container = new VisualElement()
                .BgColor(Color.grey)
                .Size(500,800));
            container.Add(new UiQuestion(q)
                .MinSize(300)
                .BgColor(Color.darkCyan));
            return new();
        }
    }
}