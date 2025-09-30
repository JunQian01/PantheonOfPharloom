using UnityEngine;

namespace PantheonOfPharloom
{

public class VerticalChildArranger : MonoBehaviour
{
    [SerializeField] public float spacing = 1f;
    [SerializeField] private bool arrangeOnStart = true;

    public void ArrangeChildren()
    {
        float yOffset = 0f;
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            child.localPosition = new Vector3(0f, -yOffset, 0f);
            yOffset += spacing;
        }
    }

    private void Start()
    {
        if (arrangeOnStart)
        {
            ArrangeChildren();
        }
    }
}
}