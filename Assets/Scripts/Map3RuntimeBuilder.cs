using UnityEngine;

[DefaultExecutionOrder(-1000)]
public sealed class Map3RuntimeBuilder : MonoBehaviour
{
    [SerializeField, Min(1f)] private float enemyHealthMultiplier = 2f;
    [SerializeField, Min(1f)] private float enemyRangeMultiplier = 1.5f;
    [SerializeField, Min(1f)] private float enemyDamageMultiplier = 2f;

    private void Awake()
    {
        EnemyController[] enemies = FindObjectsByType<EnemyController>(FindObjectsSortMode.None);
        foreach (EnemyController enemy in enemies)
            if (enemy != null)
                enemy.ApplyDifficultyMultipliers(enemyHealthMultiplier, enemyRangeMultiplier, enemyDamageMultiplier);
    }
}
