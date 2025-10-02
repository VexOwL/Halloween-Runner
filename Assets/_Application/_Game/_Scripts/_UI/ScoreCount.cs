using TMPro;
using UnityEngine;

public class ScoreCount : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private GameUI _UI;
    public int Score { get; private set; }
    private float _playerStartPositionZ;

    private void Awake()
    {
        _player.Dead += () => _UI.EnableGameover();

        _playerStartPositionZ = _player.transform.position.z;
    }

    private void FixedUpdate()
    {
        Score = (int)(_player.transform.position.z - _playerStartPositionZ);

        _scoreText.text = Score.ToString() + "m";
    }

    public void AddScore(int amount = 1)
    {
        Score += amount;

        _scoreText.text = Score.ToString();
    }

    public void SaveFinalScore()
    {   
        int highscore = PlayerPrefs.GetInt(Data.Prefs.Highscore, 0);

        if (Score > highscore)
        {
            PlayerPrefs.SetInt(Data.Prefs.Highscore, Score);
            PlayerPrefs.Save();
        }
    }
}