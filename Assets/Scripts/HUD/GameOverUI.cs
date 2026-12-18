using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using VContainer;

namespace ALaDoom.HUD
{
public sealed class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private float _restartDelaySeconds = 1f;
    private bool _canRestart;

    private Player.Player _player;

    private void Start()
    {
        _panel.SetActive(false);
        _player.Health.DiedEvent += OnDied;
    }

    private void Update()
    {
        if (!_canRestart)
            return;

        bool restartPressed = (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
                              || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
        if (restartPressed)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        if (_player != null)
            _player.Health.DiedEvent -= OnDied;
    }

    [Inject]
    public void Construct(Player.Player player)
    {
        _player = player;
    }

    private void OnDied()
    {
        _player.enabled = false;
        _panel.SetActive(true);
        StartCoroutine(EnableRestartAfterDelay());
    }

    private IEnumerator EnableRestartAfterDelay()
    {
        yield return new WaitForSeconds(_restartDelaySeconds);
        _canRestart = true;
    }
}
}