using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NodeSO", menuName = "Scriptable Objects/NodeSO")]
public class NodeSO : ScriptableObject
{
    public List<NodeSO> Children;
    public virtual bool EndCondition(EnemyBehaviour enemy) => true;
    public virtual bool StartCondition(EnemyBehaviour enemy) => true;
    public virtual void OnStart(EnemyBehaviour enemy) { }
    public virtual void OnUpdate(EnemyBehaviour enemy)
    {
        if (EndCondition(enemy))
            enemy.ChangeNode();
    }
    public virtual void OnFinish(EnemyBehaviour enemy) { }
}
