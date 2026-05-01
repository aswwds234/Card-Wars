using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class GamePanel : MonoBehaviour
{
    [Header("广播事件")]
    public ObjectEventSO playerTurnEnd;
    public VisualElement rootElement;

    private Label energyAmountLabel,drawAmountLabel,discardAmountLabel;


    private Button endTurnButton;

   


    private void OnEnable()
    {
        rootElement=GetComponent<UIDocument>().rootVisualElement;

        energyAmountLabel=rootElement.Q<Label>("energyAmount");
        drawAmountLabel=rootElement.Q<Label>("carddeckamount");
        discardAmountLabel=rootElement.Q<Label>("discarddeckamount");
        endTurnButton=rootElement.Q<Button>("EndTurn");

        endTurnButton.clicked+=OnEndTurnButtonClicked;

        drawAmountLabel.text="0";
        discardAmountLabel.text="0";
        energyAmountLabel.text="0";
        endTurnButton.text="回合结束";
    }
    

    private void OnEndTurnButtonClicked()
    {
        playerTurnEnd.RaisEvent(null,this);
    }

    public void UpdateDrawDeckAmount(int amount)
    {
        drawAmountLabel.text=amount.ToString();
    }

    public void UpdateDisDrawDeckAmount(int amount)
    {
        discardAmountLabel.text=amount.ToString();
    }

   public void UpdateEnergyAmout(int amount)
    {
        energyAmountLabel.text=amount.ToString();
    }


    public void OnEnemyTurnBegin()
    {
        endTurnButton.SetEnabled(false);
        endTurnButton.text="敌人回合";
    }

    public void OnPlayerTurnBegin()
    {
        endTurnButton.SetEnabled(true);
        endTurnButton.text="回合结束";
    }
}
