using UnityEngine;
using UnityEngine.UIElements;

public class GameHandler : MonoBehaviour
{
    [SerializeField] private GameObject _player;
    [SerializeField] private UIDocument _uiDocument;
    [SerializeField] private int _playerHealth;
    private Label _healthLabel;
    private Label _counterAttackLabel;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _healthLabel = _uiDocument.rootVisualElement.Q("HealthLabel") as Label;
        _healthLabel.text = "Health: " + _playerHealth;

        _counterAttackLabel = _uiDocument.rootVisualElement.Q("CounterAttackLabel") as Label;
        _counterAttackLabel.style.color = Color.gray;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            _playerHealth--;
            _healthLabel.text = "Health: " + _playerHealth;
        }

        else if (_player.GetComponent<PlayerHandler>().canCounterAttack)
        {
            _counterAttackLabel.style.color = Color.yellow;
        }

        else if (!_player.GetComponent<PlayerHandler>().canCounterAttack)
        {
            _counterAttackLabel.style.color = Color.gray;
        }
    }
}
