using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public abstract class Entity : MonoBehaviour, IAttacker, IEntity, ITargetable
{
    public virtual ITargetable Target { get; }
    public CombatStatSO CombatData => _combatStatData;
    public Weapon Weapon => _weapon;
    public Animator Animator => _animator;
    public Transform Transform => transform;
    public bool IsDead => _isDead;
    public Vector3 Position => _rigidbody?.position ?? transform.position;
    public Rigidbody Rigidbody => _rigidbody;

    [SerializeField] protected CombatStatSO _combatStatData;
    [SerializeField] protected Animator _animator;
    [SerializeField] protected Weapon _weapon;
    [SerializeField] protected Rigidbody _rigidbody;
    [SerializeField] protected Health _health;
    
    protected bool _isDead;
    protected MachineStateBehaviour<Entity> _fsm;
    
    private readonly int DeadHash = Animator.StringToHash("Dead");

    protected virtual void Awake()
    {
        _fsm = new MachineStateBehaviour<Entity>();
        _fsm.Initialize(this, OnChangeState);

        _weapon.SetAttackData(this);
        _health.Initialize(_combatStatData.MaxHp);
    }

    protected virtual void Start()
    {
        AddStates();
        AddTransition();
    }

    protected virtual void Update()
    {
        _fsm?.Update();
    }
    
    protected virtual void OnEnable()
    {
        _health.OnTakeDamage += OnTakeDamage;
        _health.OnDie += OnDead;
    }

    protected virtual void OnDisable()
    {
        _health.OnTakeDamage -= OnTakeDamage;
        _health.OnDie -= OnDead;
    }
    
    public virtual void PrepareAttack()
    {
        Weapon.SetAttack(true);
    }

    public virtual void Attack()
    {
    }

    public virtual void EndAttack()
    {
        Weapon.SetAttack(false);
    }

    public virtual void TakeDamage(IAttacker attacker)
    {
        _health.TakeDamage(attacker.CombatData.Damage);
    }
    
    protected virtual void OnDead()
    {
        _isDead = true;
        Animator.CrossFadeInFixedTime(DeadHash, 0.1f);
    }
    
    protected virtual void AddStates() { }
    protected virtual void AddTransition() { }
    protected virtual void OnChangeState(IState<Entity> toState) { }
    
    private void OnTakeDamage(float damage)
    {
        //TODO : HPBar
    }
}