using UnityEngine;

[CreateAssetMenu(fileName = "ChaseSO", menuName = "Scriptable Objects/ChaseSO")]
public class ChaseSO : NodeSO
{
    public override bool StartCondition(EnemyBehaviour enemy) => enemy.chase.GetCheck();
    public override bool EndCondition(EnemyBehaviour enemy) => !enemy.chase.GetCheck() || enemy.attack.GetCheck();
    public override void OnStart(EnemyBehaviour enemy) { }
    public override void OnUpdate(EnemyBehaviour enemy)
    {
        base.OnUpdate(enemy);
        enemy.ChaseUpdate();
    }
    public override void OnFinish(EnemyBehaviour enemy) { }
}
