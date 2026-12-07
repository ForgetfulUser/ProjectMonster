using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BattleState
{
    Choosing,
    Fighting,
    Ending
}

public class BattleSceneManager : MonoBehaviour
{
    public MonsterObject PlayerMonster_MO;
    public List<MonsterData> playerMonsters = new List<MonsterData>();
    public MonsterObject EnemyMonster_MO;
    public List <MonsterData> enemyMonsters = new List<MonsterData>();

    public List<TurnTransaction> TurnTransactions;

    public BattleNPC NPC;
    public MonsterTamer Player;

    public void StartBattle(FightSceneTransferTransaction fightSceneTransferTransaction)
    {
        playerMonsters = fightSceneTransferTransaction.playerMonsterDatas;
        SpawnMonster(playerMonsters[0], true);

        enemyMonsters = fightSceneTransferTransaction.enemyMonsterDatas;
        SpawnMonster(enemyMonsters[0], false);
        foreach(MonsterData monster in fightSceneTransferTransaction.playerMonsterDatas)
        {
            Player.ReceiveMonster(monster);
        }
    }

    public void SpawnMonster(MonsterData monsterData, bool isPlayer)
    {
        if (isPlayer)
        {
            PlayerMonster_MO.InitiateMonster(monsterData);
        }
        else
        {
            EnemyMonster_MO.InitiateMonster(monsterData);
        }
    }

    public void StartTurn(TurnTransaction turnTransaction)
    {

    }

    public IEnumerator ResolveTurnCoroutine()
    {
        // Reoder transactions
        yield return null;

        // Foreach transaction, resolve the ability (monObj.ResolveAbilityCoroutine)

        // Move to next sate
    }

    public void DamagePlayer()
    {
        StartCoroutine(DamagePlayerCoroutine());
    }

    public IEnumerator DamagePlayerCoroutine()
    {
        yield return new WaitForSeconds(1);
        PlayerMonster_MO.TakeDamage(1);
    }
}
