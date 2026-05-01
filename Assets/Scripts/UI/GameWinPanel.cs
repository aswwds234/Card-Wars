using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class GameWinPanel : MonoBehaviour
{
    private VisualElement rootElement;
    private Button pickCardButton;
    private Button backToMapButton;

    [Header("事件广播")]
    public ObjectEventSO loadMapEvent;
    public ObjectEventSO pickCardEvent;

    // 替换Awake为OnEnable + 协程延迟初始化
    private void OnEnable()
    {
        StartCoroutine(InitUIElementsAfterFrame());
    }

    private IEnumerator InitUIElementsAfterFrame()
    {
        // 等待1帧，让UIDocument完成rootVisualElement的初始化
        yield return null;

        // 重新获取UI元素
        rootElement = GetComponent<UIDocument>().rootVisualElement;
        pickCardButton = rootElement.Q<Button>("PickCardButton");
        backToMapButton = rootElement.Q<Button>("BackToMapButton");

        // 先移除旧绑定（避免重复绑定），再重新绑定点击事件
        backToMapButton.clicked -= OnBackToMapButtonClicked;
        pickCardButton.clicked -= OnPickCardButtonClicked;
        backToMapButton.clicked += OnBackToMapButtonClicked;
        pickCardButton.clicked += OnPickCardButtonClicked;

        // 调试：验证按钮是否获取成功
        Debug.Log($"pickCardButton是否为空：{pickCardButton == null}");
        Debug.Log($"backToMapButton是否为空：{backToMapButton == null}");
    }

    private void OnPickCardButtonClicked()
    {
        pickCardEvent.RaisEvent(null, this);
    }

    private void OnBackToMapButtonClicked()
    {
        loadMapEvent.RaisEvent(null, this);
    }

    public void OnFinishPickCardEvent()
    {
        pickCardButton.style.display = DisplayStyle.None;
    }
}
