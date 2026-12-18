using ALaDoom.Audio;
using ALaDoom.Locomotion;
using ALaDoom.Weapons;
using UnityEngine;

namespace ALaDoom.Enemies
{
[CreateAssetMenu(menuName = "A-La-Doom/Enemy", fileName = "Enemy")]
public sealed class EnemyDefinition : ScriptableObject
{
    [Header("Stats (Doom info.c)"), SerializeField, Min(1)]
    private int _health = 20;
    [SerializeField, Range(0, 255), Tooltip("Doom painchance: x/256 to flinch on a hit.")]
    private int _painChance = 200;
    [SerializeField] private MoveSettings _moveSettings = new();
    [SerializeField] private JumpSettings _jumpSettings = new();

    [Header("AI"), SerializeField, Min(0f), Tooltip("Wakes up when the player is visible within this distance.")]
    private float _sightRange = 40f;
    [SerializeField, Min(0f), Tooltip("Starts an attack inside this distance. Stops walking inside it too.")]
    private float _attackRange = 30f;
    [SerializeField, Min(0f)] private float _attackCooldown = 1f;
    [SerializeField, Min(0f), Tooltip("Keeps walking toward the player until this close.")]
    private float _stopDistance = 8f;
    [SerializeField, Tooltip("Sidesteps left/right while the attack is on cooldown.")]
    private bool _strafeWhileReloading;

    [Header("Attack"), SerializeField] private ShotPattern _shot;
    [SerializeField] private LayerMask _shotMask = Physics.DefaultRaycastLayers;

    [Header("Frames (tics)"), SerializeField] private EnemyFrame[] _idleFrames;
    [SerializeField] private EnemyFrame[] _walkFrames;
    [SerializeField] private EnemyFrame[] _attackFrames;
    [SerializeField] private EnemyFrame[] _painFrames;
    [SerializeField] private EnemyFrame[] _deathFrames;

    [Header("Sounds (Doom info.c)"), SerializeField] private SoundDefinition _seeSound;
    [SerializeField] private SoundDefinition _attackSound;
    [SerializeField] private SoundDefinition _painSound;
    [SerializeField] private SoundDefinition _deathSound;

    public int Health => _health;
    public int PainChance => _painChance;
    public MoveSettings MoveSettings => _moveSettings;
    public JumpSettings JumpSettings => _jumpSettings;
    public float SightRange => _sightRange;
    public float AttackRange => _attackRange;
    public float AttackCooldown => _attackCooldown;
    public float StopDistance => _stopDistance;
    public bool StrafeWhileReloading => _strafeWhileReloading;
    public ShotPattern Shot => _shot;
    public LayerMask ShotMask => _shotMask;
    public EnemyFrame[] IdleFrames => _idleFrames;
    public EnemyFrame[] WalkFrames => _walkFrames;
    public EnemyFrame[] AttackFrames => _attackFrames;
    public EnemyFrame[] PainFrames => _painFrames;
    public EnemyFrame[] DeathFrames => _deathFrames;
    public SoundDefinition SeeSound => _seeSound;
    public SoundDefinition AttackSound => _attackSound;
    public SoundDefinition PainSound => _painSound;
    public SoundDefinition DeathSound => _deathSound;
}
}
