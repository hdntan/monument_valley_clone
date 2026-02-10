using UnityEngine;
using System;

public class Clickable : MonoBehaviour
{
    // Nodes under this Transform
        [SerializeField]private Node[] childNodes;
     public Node[] ChildNodes => childNodes;

        // invoked when collider is clicked
        public Action<Clickable,Vector3> clickAction;

        private void Awake()
        {
            this.childNodes = GetComponentsInChildren<Node>();
        }

        // Called when the collider is clicked
        private void OnMouseDown()
        {
            Debug.Log("Clicked on " + this.name);
            if (clickAction != null)
            {
                // Get world position from raycast
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit))
                {
                    clickAction.Invoke(this, hit.point);
                }
            }
        }
}
