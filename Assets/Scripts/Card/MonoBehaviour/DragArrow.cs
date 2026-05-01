using UnityEngine;

public class DragArrow : MonoBehaviour
{
    private LineRenderer lineRenderer;

    public int pointsCount;

    public float arcModifier;

    private Vector3 mousePos;

    private void Awake()
    {
        lineRenderer=GetComponent<LineRenderer>();
    }

    private void Update()
    {
        mousePos=Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x,Input.mousePosition.y,10f));
        // lineRenderer.SetPosition(0,transform.position);
        // lineRenderer.SetPosition(1,mousePos);
        
        SetArrowPosition();
    }

    public void SetArrowPosition()
    {
        Vector3 cardPosition=transform.position;
        Vector3 direction=mousePos-cardPosition;
        Vector3 normalizedDirection=direction.normalized;

        Vector3 perpendicular=new(-normalizedDirection.y,normalizedDirection.x,normalizedDirection.z);

        Vector3 offset=perpendicular*arcModifier;

        Vector3 controlPoint=(cardPosition+mousePos)/2+offset;

        lineRenderer.positionCount=pointsCount;

        for(int i = 0; i < pointsCount; i++)
        {
            float t=i/(float)(pointsCount-1);
            Vector3 point=CalculateQuadraticBezierPoint(t,cardPosition,controlPoint,mousePos);
            lineRenderer.SetPosition(i,point);
        }

    }

    Vector3 CalculateQuadraticBezierPoint(float t,Vector3 p0,Vector3 p1,Vector3 p2)
    {
        float u=1-t;
        float tt=t*t;
        float uu=u*u;

        Vector3 p=uu*p0;
        p+=2*u*t*p1;
        p+=tt*p2;

        return p;
    }
}
