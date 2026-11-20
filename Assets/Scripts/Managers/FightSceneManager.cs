using UnityEngine;

public class FightSceneManager : MonoBehaviour
{
    public MonsterObject PlayerMonster_MO;
    public MonsterObject EnemyMonster_MO;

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
}
