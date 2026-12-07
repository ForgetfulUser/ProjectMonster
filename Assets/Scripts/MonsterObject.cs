using UnityEngine;

public class MonsterObject : MonoBehaviour
{
    [Header("Data")]
    public MonsterData MonsterData;
    // public MonsterAbilityData;

    [Header("Components")]
    public SpriteRenderer Sprite;
    public SpriteRenderer HealthBarForeground;

    public void InitiateMonster(MonsterData monsterData)
    {
        Sprite.sprite = monsterData.Sprite;
        // TODO: Load MonsterAbilityData for the monster
    }

    public void TakeDamage(float damage)
    {
        if (damage < 0) return;
        if (MonsterData.TempHealth > 0)
        {
            MonsterData.TempHealth -= (int)damage;
            if(MonsterData.TempHealth < 0)
            {
                damage = Mathf.Abs(MonsterData.TempHealth);
                MonsterData.TempHealth = 0;
            }
        }

        MonsterData.Health.x -= (int)damage;
        float healPercent = (float)MonsterData.Health.x / (float)MonsterData.Health.y;
        Vector3 newScale = new Vector3(healPercent, 1, 1);
        HealthBarForeground.transform.localScale = newScale;
    }
}
