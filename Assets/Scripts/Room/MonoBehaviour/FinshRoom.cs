using UnityEngine;

public class FinshRoom : MonoBehaviour
{
    public ObjectEventSO loadMapEvent;
    private void OnMouseDown()
    {
        //返回地图
        loadMapEvent.RaisEvent(null,this);
        
    }
}