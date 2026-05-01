using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Linq;
using System;
using UnityEngine.UIElements;

public class MapGenerator : MonoBehaviour
{
    [Header(header:"地图配置表")]
    public MapConfigS0 mapConfigS0;
    [Header(header:"地图布局")]
    public MapLayoutSO mapLayout;
    [Header(header:"预制体")]
    public Room roomPrefab;

    public LineRenderer linePrefab;

    private float screenHeight;

    private float screenWidth;

    private float lineWidth;

    private Vector3 generatePoint;

    public float border;

    private List<Room> rooms=new();

    private List<LineRenderer> lines=new();

    public List<RoomDataSO> roomDataList=new();

    private Dictionary<RoomType,RoomDataSO> roomDataDict=new();

    private void Awake()
    {
        screenHeight=Camera.main.orthographicSize*2;
        screenWidth=screenHeight*Camera.main.aspect;

        lineWidth=screenHeight/(mapConfigS0.roomBlueprints.Count+1);

        foreach(var roomData in roomDataList)
        {
            roomDataDict.Add(roomData.roomType,roomData);
        }
    }

    //private void Start()
    //{
    //CreateMap();
    //}

    private void OnEnable()
    {
        if (mapLayout.mapRoomDataList.Count > 0)
            LoadMap();
        else
        CreateMap();
    }

    public void CreateMap()
    {
        //创建前一行房间列表
        List<Room> previosLineRooms=new();
        for(int line = 0; line < mapConfigS0.roomBlueprints.Count; line++)
        {
            var blueprint=mapConfigS0.roomBlueprints[line];

            var amount=UnityEngine.Random.Range(blueprint.min,blueprint.max);

            var startWidth=screenWidth/2-screenWidth/(amount+1);

            generatePoint=new Vector3(startWidth,-screenHeight/2+border+lineWidth*line,0);

            var newPosition=generatePoint;

            //创建当前房间列表
            List<Room> currentLineRooms=new();

            var roomGapX=screenWidth/(amount+1);

            for(int i = 0; i < amount; ++i)
            {
                newPosition.x=startWidth-roomGapX*i;
                if (line == mapConfigS0.roomBlueprints.Count - 1)
                {
                    newPosition.y=screenHeight/2-border;
                }
                else
                {
                newPosition.y=generatePoint.y+UnityEngine.Random.Range(-border/4,border/4);
                }
                //生成房间
                var room=Instantiate(roomPrefab,newPosition,Quaternion.identity,transform);
                RoomType newType=GetRandomRoomType(mapConfigS0.roomBlueprints[line].roomType);

                //设置只有第1行房间可以进入其他房间锁
                if (line == 0)
                {
                    room.roomState=RoomState.Attainable;    
                }
                else
                {
                    room.roomState=RoomState.Locked;
                }
                
                room.SetupRoom(i,line,GetRoomData(newType));
                rooms.Add(room);
                currentLineRooms.Add(room);
            }


            //判断当前行是否为第一行，不是则连接上一行
            if (previosLineRooms.Count > 0)
            {
                //创建两个列表房间连线
                CreateConnections(previosLineRooms,currentLineRooms);
            }
            previosLineRooms=currentLineRooms;
        }
    
        SaveMap();
    }

   private void CreateConnections(List<Room> line1, List<Room> line2)
{
    // 按X坐标排序（假设从左到右）
    var sortedLine1 = line1.OrderBy(r => r.transform.position.x).ToList();
    var sortedLine2 = line2.OrderBy(r => r.transform.position.x).ToList();

    int n = sortedLine1.Count;
    int m = sortedLine2.Count;

    if (n <= m)
    {
        // 将line2分成n个连续的非空段，每段对应一个line1房间
        List<int> splitPoints = GenerateSplitPoints(m, n);
        int start = 0;
        for (int i = 0; i < n; i++)
        {
            int end = (i < n - 1) ? splitPoints[i] - 1 : m - 1;
            for (int j = start; j <= end; j++)
            {
                CreateLine(sortedLine1[i], sortedLine2[j]);
            }
            start = end + 1;
        }
    }
    else // n > m
    {
        // 将line1分成m个连续的非空段，每段对应一个line2房间
        List<int> splitPoints = GenerateSplitPoints(n, m);
        int start = 0;
        for (int i = 0; i < m; i++)
        {
            int end = (i < m - 1) ? splitPoints[i] - 1 : n - 1;
            for (int j = start; j <= end; j++)
            {
                CreateLine(sortedLine1[j], sortedLine2[i]);
            }
            start = end + 1;
        }
    }
}

/// <summary>
/// 生成分割点，将 total 个元素分成 k 个非空连续段，返回 k-1 个递增的分割点（每个点表示下一段的起始索引）
/// </summary>
private List<int> GenerateSplitPoints(int total, int k)
{
    if (k <= 1) return new List<int>();
    HashSet<int> pointsSet = new HashSet<int>();
    while (pointsSet.Count < k - 1)
    {
        // 分割点取值范围 [1, total-1] 确保每段非空
        pointsSet.Add(UnityEngine.Random.Range(1, total));
    }
    return pointsSet.OrderBy(x => x).ToList();
}

/// <summary>
/// 创建两个房间之间的连线
/// </summary>
private void CreateLine(Room roomA, Room roomB)
{
    var line = Instantiate(linePrefab, transform);
    line.SetPosition(0, roomA.transform.position);
    line.SetPosition(1, roomB.transform.position);
    lines.Add(line);

     roomA.linkTo.Add(new Vector2Int(roomB.column, roomB.line));
}

    [ContextMenu(itemName:"ReGenerateRoom")]
    public void ReGenerateRoom()
    {
        foreach(var room in rooms)
        {
            Destroy(room.gameObject);
        }

        foreach(var line in lines)
        {
            Destroy(line.gameObject);
        }
        rooms.Clear();
        lines.Clear();

        CreateMap();
    }

    private RoomDataSO GetRoomData(RoomType roomType)
    {
        return roomDataDict[roomType];
    }

    private RoomType GetRandomRoomType(RoomType flags)
    {
        string[] options=flags.ToString().Split(separator:',');

        string randomOption=options[UnityEngine.Random.Range(minInclusive:0,options.Length)];

        RoomType roomType=(RoomType)Enum.Parse(typeof(RoomType),randomOption);

        return roomType;
    }

    private void SaveMap()
    {
        mapLayout.mapRoomDataList=new();

        //添加所有已经生成的房间
        for(int i = 0;i < rooms.Count; ++i)
        {
            var room=new MapRoomData
            {
            posX=rooms[i].transform.position.x,
            posY=rooms[i].transform.position.y,
            colum=rooms[i].column,
            line=rooms[i].line,
            roomData=rooms[i].roomData,
            roomState=rooms[i].roomState,
            linkTo=rooms[i].linkTo
            };

            mapLayout.mapRoomDataList.Add(room);
        }

        mapLayout.linePositionList=new();
        //添加所有连线
        for(int i = 0; i < lines.Count; i++)
        {
            var line=new LinePosition()
            {
              startPos=new SeriallizeVector3(lines[i].GetPosition(index:0)),  
              endPos=new SeriallizeVector3(lines[i].GetPosition(index:1))
            };

            mapLayout.linePositionList.Add(line);
        }
    }

    private void LoadMap()
    {
        //读取房间数据生成房间
        for(int i = 0; i < mapLayout.mapRoomDataList.Count; i++)
        {
            var newPos=new Vector3(mapLayout.mapRoomDataList[i].posX,mapLayout.mapRoomDataList[i].posY,z:0);
            var newRoom=Instantiate(roomPrefab,newPos,Quaternion.identity,transform);
            newRoom.roomState=mapLayout.mapRoomDataList[i].roomState;
            newRoom.SetupRoom(mapLayout.mapRoomDataList[i].colum,mapLayout.mapRoomDataList[i].line,mapLayout.mapRoomDataList[i].roomData);
            newRoom.linkTo=mapLayout.mapRoomDataList[i].linkTo;
            rooms.Add(newRoom);
        }

        //读取连线
        for(int i = 0; i < mapLayout.linePositionList.Count; i++)
        {
            var line=Instantiate(linePrefab,transform);
            line.SetPosition(index:0,mapLayout.linePositionList[i].startPos.ToVector3());
            line.SetPosition(index:1,mapLayout.linePositionList[i].endPos.ToVector3());

            lines.Add(line);
        }
    }
}
