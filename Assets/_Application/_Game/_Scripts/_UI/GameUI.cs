using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour, IButtonManager
{
    [Header("References:")]
    [SerializeField] private ScoreCount _scoreCount;
    [SerializeField] private UIGameOver _gameOverScreen;
    [SerializeField] private UIPause _pauseScreen;

    [Header("Buttons:")]
    [SerializeField] private Button _pauseButton;

    private SoundTrigger _soundTrigger;

    private void Awake()
    {
        _soundTrigger = GetComponent<SoundTrigger>();

        SignButtons();

        TrakingUserExperience.Instance?.StartLevel();
    }

    public void EnableGameover()
    {
        _gameOverScreen.gameObject.SetActive(true);
        
        _gameOverScreen.Initialize(_scoreCount.Score);

        _scoreCount.SaveFinalScore();

        TrakingUserExperience.Instance?.ResultLevel(true, _scoreCount.Score);
    }

    public void EnablePause()
    {
        _pauseScreen.gameObject.SetActive(true);
    }

    public void SignButtons()
    {
        // _pauseButton.onClick.AddListener(EnablePause);
        // _pauseButton.onClick.AddListener(() => _soundTrigger.PlaySound());
    }
}