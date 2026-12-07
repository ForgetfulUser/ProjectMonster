using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    public List<BattleNPC> NPCs;
    
    public void StartBattle(List<MonsterData> monsters)
    {
        NPCs[0].Monsters = monsters;
    }
}

