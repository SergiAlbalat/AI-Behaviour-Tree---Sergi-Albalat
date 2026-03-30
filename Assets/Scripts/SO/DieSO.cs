using UnityEngine;

[CreateAssetMenu(fileName = "DieSO", menuName = "Scriptable Objects/DieSO")]
public class DieSO : NodeSO
{
    public override bool StartCondition(EnemyBehaviour enemy) => enemy.die.GetCheck();
    public override bool EndCondition(EnemyBehaviour enemy) => !enemy.die.GetCheck();
    public override void OnStart(EnemyBehaviour enemy)
    {
        Destroy(enemy.gameObject);
    }
}
