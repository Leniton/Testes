using System;
using Form;
using UI.Utils;
using UnityEngine;
using UnityEngine.UIElements;

public class Main : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    
    private VisualElement root => uiDocument.rootVisualElement;

    private void Awake()
    {
        uiDocument ??= GetComponent<UIDocument>();
        root.AlignItems(Align.Center)
            .JustifyContent(Justify.Center);
        VisualElement container;
        IDirector director = new TestDirector();
        director.Setup(root);
        // root.Add(container = new VisualElement()
        //     .BgColor(Color.grey)
        //     .Size(500,800));
        // container.Add(new OptionQuestion(false, "a", "b", "c")
        //     .MinSize(300)
        //     .BgColor(Color.darkGreen));
    }
}
