#nullable enable
using UnityEngine.UIElements;

namespace Form
{
    public abstract class Question<T> : VisualElement
    {
        public virtual T? value { get; protected set; }
    }
}