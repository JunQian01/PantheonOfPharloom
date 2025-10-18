using UnityEngine;

namespace PantheonOfPharloom
{

    public class ChildArranger : MonoBehaviour
    {
        [SerializeField] public float spacing = 1f;
        [SerializeField] public bool arrangeOnStart = true;

        public void ArrangeChildrenVertical()
        {
            float yOffset = 0f;
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                child.localPosition = new Vector3(0f, -yOffset, 0f);
                yOffset += spacing;
            }
        }

        public void ArrangeChildrenHorizontal()
        {
            float xOffset = 0f;
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                child.localPosition = new Vector3(xOffset, 0f, 0f);
                xOffset -= spacing;
            }
        }

        private void Start()
        {
            if (arrangeOnStart)
            {
                ArrangeChildrenVertical();
            }
        }
    }
}