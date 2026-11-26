using System;
using UnityEngine;
using UnityEngine.UIElements;

public class Main : MonoBehaviour
{
    [SerializeField] UIDocument uiDocument;
    
    private VisualElement root => uiDocument.rootVisualElement;

    private void Awake()
    {
        
    }
}
