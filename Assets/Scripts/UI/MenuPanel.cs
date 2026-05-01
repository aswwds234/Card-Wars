using UnityEngine;
using UnityEngine.UI;

public class MenuPanel : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button QuitButton;

    public ObjectEventSO newGameEvent;

    private void OnEnable()
    {
        startButton.onClick.AddListener(NewGameButtonClicked);
        QuitButton.onClick.AddListener(QuitButtonClicked);
    }

     private void QuitButtonClicked()=>Application.Quit();

    private void NewGameButtonClicked()
    {
        newGameEvent.RaisEvent(null,this);
    }
}
