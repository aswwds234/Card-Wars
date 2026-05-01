using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class CardDeck : MonoBehaviour
{
    public CardManager cardManager;

    public CardLayoutManager layoutManager;

    public Vector3 deckPosition;

    [SerializeField]private List<CardDataSO> drawDeck = new(); //抽牌堆
    private List<CardDataSO> discardDeck = new(); //弃牌堆
    private List<Card> handCardObjectList = new(); //当前手牌(每回合)

    [Header(header:"事件广播")]
    public IntEventSO drawCountEvent;

    public IntEventSO discardCountEvent;

    public void Start()
    {
        InitializeDeck();
    }

    public void InitializeDeck()
    {
        drawDeck.Clear();
        foreach(var entry in cardManager.currentLibrary.cardLibraryList)
        {
            for(int i = 0; i < entry.amount; i++)
            {
                drawDeck.Add(entry.cardData);
            }
        }

        ShuffleDeck();
    }

    // 将 ContextMenu 放在无参方法上
    [ContextMenu("测试抽牌")]
    public void TestDrawCard()
    {
        DrawCard(5);
    }

    public void NewTurnDrawCards()
    {
        DrawCard(5);
    }

    public void DrawCard(int amount)
    {
        for(int i = 0; i < amount; ++i)
        {
            if (drawDeck.Count == 0)
            {
                foreach(var item in discardDeck)
                {
                    drawDeck.Add(item);
                }
                ShuffleDeck();
            }
            CardDataSO currentCardData = drawDeck[0];
            drawDeck.RemoveAt(0);

            //更新UI数字
            drawCountEvent.RaisEvent(drawDeck.Count,this);

            var card = cardManager.GetCardObject().GetComponent<Card>();
            //初始化
            card.Init(currentCardData);
            card.transform.position=deckPosition;

            handCardObjectList.Add(card);
            var delay=i*0.2f;
            SetCardLayout(delay);
        }

    }

    private void SetCardLayout(float delay)
    {
        for(int i = 0; i < handCardObjectList.Count; i++)
        {
            Card currentCard=handCardObjectList[i];

            CardTransform cardTransform=layoutManager.GetCardTransform(i,handCardObjectList.Count);

            //currentCard.transform.SetPositionAndRotation(cardTransform.pos,cardTransform.rotation);

            //卡牌能量判断
            currentCard.UpdateCardState();

            currentCard.isAnimating=true;
            currentCard.transform.DOMove(cardTransform.pos, 0.2f).SetDelay(delay).onComplete = () =>
            {
            currentCard.transform.DOScale(Vector3.one,0.5f).onComplete=()=>currentCard.isAnimating=false;
            currentCard.transform.DORotateQuaternion(cardTransform.rotation,0.5f);    
            };
            //设置卡牌排序
            currentCard.GetComponent<SortingGroup>().sortingOrder=i;
            currentCard.UpdatePositionRotation(cardTransform.pos,cardTransform.rotation);
        }
    }

    //洗牌
    private void ShuffleDeck()
    {
        discardDeck.Clear();
        //更新UI显示数量

        drawCountEvent.RaisEvent(drawDeck.Count,this);
        discardCountEvent.RaisEvent(discardDeck.Count,this);
        for(int i = 0; i < drawDeck.Count; i++)
        {
            CardDataSO temp=drawDeck[i];
            int randomIndex=Random.Range(i,drawDeck.Count);
            drawDeck[i]=drawDeck[randomIndex];
            drawDeck[randomIndex]=temp;
        }
    }

    //弃牌逻辑
    public void DiscardCard(object obj)
    {
        Card card =obj as Card;
        discardDeck.Add(card.cardData);
        handCardObjectList.Remove(card);

        cardManager.DiscardCard(card.gameObject);

        discardCountEvent.RaisEvent(discardDeck.Count,this);
        SetCardLayout(0f);
    }

    public void OnPlayerTurnEnd()
    {
        for(int i = 0; i < handCardObjectList.Count; ++i)
        {
            discardDeck.Add(handCardObjectList[i].cardData);
            cardManager.DiscardCard(handCardObjectList[i].gameObject);
        }

        handCardObjectList.Clear();
        discardCountEvent.RaisEvent(discardDeck.Count,this);
    }

    public void ReleaseAllCards(object obj)
    {
        foreach(var card in handCardObjectList)
        {
            cardManager.DiscardCard(card.gameObject);
        }

        handCardObjectList.Clear();
        InitializeDeck();
    }
}
