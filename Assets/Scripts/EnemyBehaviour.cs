using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(MoveBehaviour))]

public class EnemyBehaviour : MonoBehaviour, IHurtable
{
    public Condition chase;
    public Condition attack;
    public Condition die;
    private int _currentHP;
    private float _attackRange;
    private NodeSO _currentNode;
    private GameObject _player;
    public MoveBehaviour moveBehaviour;
    [SerializeField] private EnemySO enemyData;
    [SerializeField] private NodeSO rootNode;

    private void Awake()
    {
        chase = new Condition("Chase");
        attack = new Condition("Attack");
        die = new Condition("Die");
        _currentHP = enemyData.HP;
        _attackRange = GetComponent<SphereCollider>().radius / 2;
        moveBehaviour = GetComponent<MoveBehaviour>();
        _currentNode = rootNode.Children.Last();
        ChangeNode();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            chase.SetCheck(true);
            _player = other.gameObject;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            chase.SetCheck(false);
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
            attack.SetCheck((_player.transform.position - transform.position).magnitude <= _attackRange);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            OnHurt();
        }
    }
    public void OnHurt()
    {
        _currentHP--;
        Debug.Log("Enemy HP: " + _currentHP);
        if(_currentHP <= 0)
        {
            die.SetCheck(true);
        }
    }
    private void Update()
    {
        _currentNode.OnUpdate(this);
    }
    public void ChangeNode()
    {
        StartCoroutine(WaitToTheEndOfFrame());
    }
    private IEnumerator WaitToTheEndOfFrame()
    {
        yield return new WaitForEndOfFrame();
        foreach(NodeSO node in rootNode.Children)
        {
            if(node.StartCondition(this))
            {
                if(_currentNode != null)
                {
                    _currentNode.OnFinish(this);
                }
                _currentNode = node;
                _currentNode.OnStart(this);
                break;
            }
        }
    }
    public void ChaseUpdate()
    {
        moveBehaviour.SetChaseDestination(_player);
    }
    public void HurtPlayer()
    {
        if(_player != null)
        {
            _player.GetComponent<Player>().OnHurt();
        }
    }
}
