using UnityEngine;

[CreateAssetMenu(fileName = "PatrolSO", menuName = "Scriptable Objects/PatrolSO")]
public class PatrolSO : NodeSO
{
    public override bool StartCondition(EnemyBehaviour enemy) => true;
    public override bool EndCondition(EnemyBehaviour enemy) => enemy.chase.GetCheck() || enemy.attack.GetCheck();
    public override void OnStart(EnemyBehaviour enemy) { }
    public override void OnUpdate(EnemyBehaviour enemy)
    {
        base.OnUpdate(enemy);
        enemy.moveBehaviour.SetPatrolDestination();
    }
    public override void OnFinish(EnemyBehaviour enemy) { }
}
