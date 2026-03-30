using UnityEngine;

[CreateAssetMenu(fileName = "AttackSO", menuName = "Scriptable Objects/AttackSO")]
public class AttackSO : NodeSO
{
    public override bool StartCondition(EnemyBehaviour enemy) => enemy.attack.GetCheck();
    public override bool EndCondition(EnemyBehaviour enemy) => !enemy.attack.GetCheck() || enemy.die.GetCheck();
    public override void OnStart(EnemyBehaviour enemy)
    {
        enemy.moveBehaviour.StopMovement();
    }
    public override void OnUpdate(EnemyBehaviour enemy)
    {
        base.OnUpdate(enemy);
        enemy.HurtPlayer();
    }
    public override void OnFinish(EnemyBehaviour enemy) { }
}
