using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header(header:"地图布局")]
    public MapLayoutSO mapLayout;

    public List<Enemy> aliveEnemyList=new();

    [Header("事件广播")]
    public ObjectEventSO gameWinEvent;

    public ObjectEventSO gameOverEvent;
    //房间加载时监听
    public void UpdateMapLayoutData(object value)
    {
        var roomVector=(Vector2Int)value;
        if(mapLayout.mapRoomDataList.Count==0) return;
        var currentRoom=mapLayout.mapRoomDataList.Find(r=>r.colum==roomVector.x&&r.line==roomVector.y);

        currentRoom.roomState=RoomState.Visited;
        //更新相邻房间数量
        var sameLineRooms=mapLayout.mapRoomDataList.FindAll(r=>r.line==currentRoom.line);

        foreach(var room in sameLineRooms)
        {
            if (room.colum != roomVector.x)
            {
                room.roomState=RoomState.Locked;
            }
        }

        foreach(var link in currentRoom.linkTo)
        {
            var linedRoom=mapLayout.mapRoomDataList.Find(r=>r.colum==link.x&&r.line==link.y);
            linedRoom.roomState=RoomState.Attainable;
        }

        aliveEnemyList.Clear();
    }

    public void OnRoomLoadedEvent(object obj)
    {
        
        var enemies=FindObjectsByType<Enemy>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        foreach(var enemy in enemies)
        {
            aliveEnemyList.Add(enemy);
        }
    }

    public void OnCharacterDeadEvent(object character)
    {
        if(character is Player)
        {
            //发出失败通知
            StartCoroutine(EventDelayAction(gameOverEvent));
        }
        if(character is Boss)
        {
           StartCoroutine(EventDelayAction(gameOverEvent)); 
        }else if(character is Enemy)
        {
            aliveEnemyList.Remove(character as Enemy);

            if (aliveEnemyList.Count == 0)
            {
                //发出获胜条件
                StartCoroutine(EventDelayAction(gameWinEvent));
            }

            
        }

        
    }

    IEnumerator EventDelayAction(ObjectEventSO eventSO)
    {
        yield return new WaitForSeconds(1.5f);
        eventSO.RaisEvent(null,this);
    }

    public void OnNewGameEvent()
    {
        mapLayout.mapRoomDataList.Clear();
        mapLayout.linePositionList.Clear();
    }
}
