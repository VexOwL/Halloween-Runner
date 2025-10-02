using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIGameOver : MonoBehaviour, IButtonManager
{   
    [Header("References:")]
    [SerializeField] private TMP_Text _finalScore;
    
    [Header("Buttons:")]
    [SerializeField] private Button _buttonRestart;
    [SerializeField] private Button _buttonMenu;

    private SoundTrigger _soundTrigger;

    private void Awake()
    {
        _soundTrigger = GetComponent<SoundTrigger>();

        SignButtons();
    }

    public void Initialize(int score)
    {
        _finalScore.text = score.ToString();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMenu()
    {
        Time.timeScale = 1;
        
        SceneManager.LoadScene(Data.Scene.Menu);
    }

    public void SignButtons()
    {
        _buttonRestart.onClick.AddListener(Restart);
        _buttonRestart.onClick.AddListener(() => _soundTrigger.PlaySound());

        _buttonMenu.onClick.AddListener(LoadMenu);
        _buttonMenu.onClick.AddListener(() => _soundTrigger.PlaySound());
    }
}