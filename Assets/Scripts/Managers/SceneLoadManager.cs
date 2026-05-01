using System.Data.Common;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

public class SceneLoadManager : MonoBehaviour
{
    private AssetReference currentScene;

    public AssetReference map;
    public AssetReference menu;

    public Vector2Int currentRoomVector;

    private Room currentRoom;

    [Header(header:"广播")]
    public ObjectEventSO afterRoomLoadedEvent;

    public ObjectEventSO updateRoomEvent;

    private void Awake()
    {
        currentRoomVector=Vector2Int.one*-1;
        LoadMenu();
    }

    //在房间加载事件中监听
    public async void OnLoadRoomEvent(object data)
    {
        if(data is Room)
        {
            currentRoom=data as Room;
            var currentData=currentRoom.roomData;
            currentRoomVector=new(currentRoom.column,currentRoom.line);

            currentScene=currentData.sceneToLoad;
        }
        await UnloadSceneTask();
        //加载房间
        await LoadSceneTask();

        afterRoomLoadedEvent.RaisEvent(currentRoom,this);
    }

    //异步操作加载场景
    private async Awaitable LoadSceneTask()
    {
        var s=currentScene.LoadSceneAsync(LoadSceneMode.Additive);
        await s.Task;

        if (s.Status == AsyncOperationStatus.Succeeded)
        {
            SceneManager.SetActiveScene(s.Result.Scene);
        }
    }

    private async Awaitable UnloadSceneTask()
    {
        await SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
    }

    //监听返回房间的事件函数
    public async void LoadMap()
    {
        await UnloadSceneTask();
        if (currentRoomVector != Vector2.one *-1)
        {
            updateRoomEvent.RaisEvent(currentRoomVector,this);
        }

        currentScene=map;
        await LoadSceneTask();
    }

    public async void LoadMenu()
    {
        if (currentScene != null)
            await UnloadSceneTask();
        currentScene=menu;
        await LoadSceneTask();
    }
}
