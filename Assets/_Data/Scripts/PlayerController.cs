using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;



public class PlayerController : MonoBehaviour
{
    public bool walking = false;

    [Space]
    public Transform currentWalkable;

    public Transform clickedWalkable;
    public Transform indicator;
    [Space]

    public List<Transform> finalPath = new List<Transform>();

    private float blend;

    private void Start()
    {
        this.RayCastDown();
    }

    protected void Update()
    {
        this.RayCastDown();
        this.HandleClickedWalkable();
    }

    public void RayCastDown()
    {
        Ray playerRay = new Ray(transform.GetChild(0).position, -transform.up);
        RaycastHit hit;
        if (Physics.Raycast(playerRay, out hit, 2f))
        {
            if (hit.transform.GetComponent<Walkable>() != null)
            {
                currentWalkable = hit.transform;
            }
        }
    }

    public void HandleClickedWalkable()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(mouseRay, out hit, 100f))
            {
                if (hit.transform.GetComponent<Walkable>() != null)
                {
                    this.clickedWalkable = hit.transform;
                    
                    this.FindPath();
                }
            }
        }
    }

    public void FindPath()
    {
        List<Transform> nextWalkables = new List<Transform>();
        List<Transform> visitedWalkables = new List<Transform>();

        foreach (WalkPath path in currentWalkable.GetComponent<Walkable>().possiblePaths)
        {
            if (path.isActive)
            {
                nextWalkables.Add(path.target);
                path.target.GetComponent<Walkable>().previousBlock = currentWalkable;
            }
        }
        visitedWalkables.Add(currentWalkable);
        Debug.Log("Next Walkables: " + nextWalkables.Count);
        if (nextWalkables.Count == 0)
        {
            Debug.LogWarning("FindPath: no available next walkables from current position.");
            return;
        }

        this.ExploreWalkable(nextWalkables, visitedWalkables);
        this.BuildPath();

    }

    public void ExploreWalkable(List<Transform> nextWalkables, List<Transform> visitedWalkables)
    {
        if (nextWalkables == null || nextWalkables.Count == 0)
        {
            Debug.LogWarning("ExploreWalkable: no more walkables to explore.");
            return;
        }

        Transform current = nextWalkables[0];
        nextWalkables.RemoveAt(0);

        if (current == clickedWalkable)
        {
            Debug.Log("Path Found!");
            return;
        }

        foreach (WalkPath path in current.GetComponent<Walkable>().possiblePaths)
        {
            if (path.isActive && !visitedWalkables.Contains(path.target))
            {
                nextWalkables.Add(path.target);
                path.target.GetComponent<Walkable>().previousBlock = current;
            }
        }
        visitedWalkables.Add(current);
        if (nextWalkables.Any())
        {
            ExploreWalkable(nextWalkables, visitedWalkables);
        }

        

    }

    void BuildPath()
    {
        finalPath.Clear();
        Transform cube = this.clickedWalkable;
        while (cube != this.currentWalkable)
        {
            finalPath.Add(cube);
            if (cube.GetComponent<Walkable>().previousBlock != null)
                cube = cube.GetComponent<Walkable>().previousBlock;
            else
                return;
        }

       // finalPath.Insert(0, this.currentWalkable);

        this.FollowPath();
    }

    void FollowPath()
    {
        Sequence s = DOTween.Sequence();

        walking = true;

        for (int i = finalPath.Count - 1; i >= 0; i--)
        {
            float time = finalPath[i].GetComponent<Walkable>().isStair ? 1.5f : 1;

            s.Append(transform.DOMove(finalPath[i].GetComponent<Walkable>().GetWalkPoint(), .2f * time).SetEase(Ease.Linear));

            if(!finalPath[i].GetComponent<Walkable>().dontRotate)
               s.Join(transform.DOLookAt(finalPath[i].position, .1f, AxisConstraint.Y, Vector3.up));
        }

        // if (this.clickedWalkable.GetComponent<Walkable>().isButton)
        // {
        //     s.AppendCallback(()=>GameManager.instance.RotateRightPivot());
        // }

        s.AppendCallback(() => Clear());
    }

    

    void Clear()
    {
        foreach (Transform t in finalPath)
        {
            t.GetComponent<Walkable>().previousBlock = null;
        }
        finalPath.Clear();
        walking = false;
    }
}
