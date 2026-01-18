using System.Collections.Generic;
using UnityEngine;

public class Walkable : MonoBehaviour
{
  public List<WalkPath> possiblePaths = new List<WalkPath>();

    [Space]

    public Transform previousBlock;

    [Space]

    [Header("Booleans")]
    public bool isStair = false;
    public bool movingGround = false;
    public bool isButton;
    public bool dontRotate;

    [Space]

   public float walkPointOffset = 0.5f;
   public float stairOffset = 0.4f;

   public Vector3 GetWalkPoint()
    {
        float stair = isStair ? stairOffset : 0f;
        return transform.position + transform.up * walkPointOffset - transform.up * stair;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.gray;
        Gizmos.DrawSphere(GetWalkPoint(), 0.1f);   
        
        foreach (WalkPath path in this.possiblePaths)
        {
            if (path.isActive && path.target != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(GetWalkPoint(), path.target.GetComponent<Walkable>().GetWalkPoint());
            }
        }
    }
}

[System.Serializable]
public class WalkPath
{
    public Transform target;
    public bool isActive = true;

}
