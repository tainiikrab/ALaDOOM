using ALaDoom.Audio;
using UnityEngine;

namespace ALaDoom.Enemies
{
public sealed class EnemySoundEffects : MonoBehaviour
{
    [SerializeField] private Enemy _enemy;
    [SerializeField] private EnemyDefinition _definition;
    [SerializeField] private SoundSource _source;

    private void OnEnable()
    {
        _enemy.AlertedEvent += OnAlerted;
        _enemy.DidAttackEvent += OnDidAttack;
        _enemy.PainEvent += OnPain;
        _enemy.DiedEvent += OnDied;
    }

    private void OnDisable()
    {
        _enemy.AlertedEvent -= OnAlerted;
        _enemy.DidAttackEvent -= OnDidAttack;
        _enemy.PainEvent -= OnPain;
        _enemy.DiedEvent -= OnDied;
    }

    private void OnAlerted()
    {
        _source.Play(_definition.SeeSound);
    }

    private void OnDidAttack()
    {
        _source.Play(_definition.AttackSound);
    }

    private void OnPain()
    {
        _source.Play(_definition.PainSound);
    }

    private void OnDied()
    {
        _source.Play(_definition.DeathSound);
    }
}
}