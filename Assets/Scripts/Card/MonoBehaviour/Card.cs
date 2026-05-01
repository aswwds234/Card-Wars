using System.Data.Common;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;


public class Card : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    [Header(header:"组件")]

    public SpriteRenderer cardSprite;

    public TextMeshPro costText,descriptionText,typeText,nameText;

    public CardDataSO cardData;

    [Header(header:"原始数据")]
    public Vector3 originalPosition;

    public Quaternion originalRotation;

    public int originallayerOrder;

    public bool isAnimating;

    public bool isAvailiable;

    public Player player;

    [Header("广播事件")]
    public ObjectEventSO discardCardEvent;

    public IntEventSO costEvent;

    public void Start()
    {
        Init(cardData);
    }

    public void Init(CardDataSO data)
    {
        cardData=data;
        cardSprite.sprite=data.cardImage;
        costText.text=data.cost.ToString();
        descriptionText.text=data.description;
        nameText.text=data.cardName;
        typeText.text=data.cardType switch
        {
            CardType.Attack=>"攻击",
            CardType.Skill=>"技能",
            CardType.Abilities=>"能力",
            _=>throw new System.NotImplementedException(),
        };

        player=GameObject.FindWithTag("Player").GetComponent<Player>();
    }

    public void UpdatePositionRotation(Vector3 position,Quaternion rotation)
    {
        originalPosition=position;
        originalRotation=rotation;
        originallayerOrder=GetComponent<SortingGroup>().sortingOrder;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(isAnimating) {return;}
        ResetCardTransform();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        

        if(isAnimating) 
        {
            return;
        }
        transform.position=originalPosition+Vector3.up;
        transform.rotation=Quaternion.identity;
        GetComponent<SortingGroup>().sortingOrder=20;
    }

    public void ResetCardTransform()
    {
        transform.SetPositionAndRotation(originalPosition,originalRotation);
        GetComponent<SortingGroup>().sortingOrder=originallayerOrder;
    }

    public void ExecuteCardEffects(CharacterBase from,CharacterBase target)
    {
        //TODO:减少能量，回收卡牌
        costEvent.RaisEvent(cardData.cost,this);
        discardCardEvent.RaisEvent(this,this);
        foreach(var effect in cardData.effects)
        {
            effect.Execute(from,target);
        }
    }

    public void UpdateCardState()
    {
        isAvailiable=cardData.cost<=player.CurrentMana;
        costText.color=isAvailiable?Color.green:Color.red;
    }
}
