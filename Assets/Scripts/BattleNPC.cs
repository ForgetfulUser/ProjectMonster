using System.Collections.Generic;
using UnityEngine;

public enum NPCState
{
    Attack,
    Item,
    SwapMon
}

public class BattleNPC : MonsterTamer
{
    //public List<MonsterData> MonsterDatas = new List<MonsterData>();
    TurnTransaction turn = new TurnTransaction();
    NPCState state;
    //Inventory

    public TurnTransaction GenerateTurn()
    {
        // Reset Turn Transaction
        turn.AbilityIndex = -1;
        turn.MonsterIndex = -1;
        // turn.Item = null;

        // Should attack or use item?
        state = NPCState.Attack;

        // Determine Attack Or Use Item
        switch (state)
        {
            case NPCState.Attack:
                GenerateAttack();
                break;
            case NPCState.Item:
                //UseItem();
                break;
            case NPCState.SwapMon:
                //SwapMon();
                break;
        }

        return turn;
    }

    public void GenerateAttack()
    {
        turn.AbilityIndex = Random.Range(0, 4);
    }
}
