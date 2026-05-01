using System;
using Unity.VisualScripting;
using UnityEngine;

public class CharacterBase : MonoBehaviour
{
   public int maxHp;
   
   public IntVariable hp;

   public IntVariable defense;

   public IntVariable buffRound;

   public int CurrentHP {get=>hp.currentValue;set=>hp.SetValue(value);}

   public int MaxHp {get=>hp.maxValue;}

   protected Animator animator;

   public bool isDead;

   //力量
   public float baseStrength=1f;

   private float strengthEffect=0.5f;

   [Header("广播")]
   public ObjectEventSO characterDeadEvent;

    protected virtual void Awake()
    {
        animator=GetComponentInChildren<Animator>();
    }

    protected virtual void Start()
    {
        hp.maxValue=maxHp;
        CurrentHP=MaxHp;
        buffRound.currentValue=buffRound.maxValue;
        ResetDefense();
    }

    protected virtual void Update()
    {
        animator.SetBool("isDead",isDead);
    }

    public virtual void TakeDamage(int damage)
    {
        var currentDamage=(damage-defense.currentValue)>=0?(damage-defense.currentValue):0;
        var currentDefense=(damage-defense.currentValue)>=0?0:(damage-defense.currentValue);
        defense.SetValue(currentDefense);
        if (CurrentHP > currentDamage)
        {
            CurrentHP-=currentDamage;
            //Debug.Log("currentHP:"+CurrentHP);
            animator.SetTrigger("hit");
        }
        else
        {
            CurrentHP=0;
            //人物死亡
            isDead=true;
            characterDeadEvent.RaisEvent(this,this);
        }
    }

    public void UpdateDefense(int amount)
    {
        var value=defense.currentValue+amount;
        defense.SetValue(value);
    }

    public void ResetDefense()
    {
        defense.SetValue(0);
    }

    public void HealHealth(int amount)
    {
        CurrentHP+=amount;
        CurrentHP=Mathf.Min(CurrentHP,MaxHp);
    }

    public void SetupStrength(int round,bool isPositive)
    {
        if (isPositive)
        {
            float newStrength=baseStrength+strengthEffect;
            baseStrength=Math.Min(newStrength,1.5f);
        }
        else
        {
            baseStrength=1-strengthEffect;
        }

        var currentRound=buffRound.currentValue+round;

        if (baseStrength == 1)
        {
            buffRound.SetValue(0);
        }
        else
        {
            buffRound.SetValue(currentRound);
        }   
    }

    //回合转换事件函数
    public void UpdateStrengthRound()
    {
        buffRound.SetValue(buffRound.currentValue-1);
        if (buffRound.currentValue <= 0)
        {
            buffRound.SetValue(0);
            baseStrength=1;        }
    }
}
