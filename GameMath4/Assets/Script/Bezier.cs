using UnityEngine;
using System.Collections.Generic;

public class Bezier : MonoBehaviour
{
    private List<Vector3> controlPoints;
    private float duration = 2f; // 날아가는 총 시간
    private float elapsed = 0f;

 
    public void Init(List<Vector3> points, float travelTime)
    {
        controlPoints = points;
        duration = travelTime;
    }

    void Update()
    {
        if (controlPoints == null) return;

        elapsed += Time.deltaTime;
        float t = elapsed / duration;

        if (t <= 1.0f)
        {
           
            transform.position = DeCasteljau(new List<Vector3>(controlPoints), t);
        }
        else
        {
            
            Destroy(gameObject);
        }
    }

    
    Vector3 DeCasteljau(List<Vector3> p, float t)
    {
        while (p.Count > 1)
        {
            int last = p.Count - 1;
            List<Vector3> next = new List<Vector3>(last);
            for (int i = 0; i < last; i++)
            {
                next.Add(Vector3.Lerp(p[i], p[i + 1], t));
            }
            p = next;
        }
        return p[0];
    }
}