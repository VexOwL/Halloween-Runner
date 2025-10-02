using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIPause : MonoBehaviour, IButtonManager
{
    [Header("Buttons:")]
    [SerializeField] private Button _buttonContinue;
    [SerializeField] private Button _buttonMenu;

    private SoundTrigger _soundTrigger;

    private void OnEnable()
    {
        Time.timeScale = 0;
    }

    private void Awake()
    {
        _soundTrigger = GetComponent<SoundTrigger>();

        SignButtons();
    }

    public void ContinueGame()
    {
        gameObject.SetActive(false);

        Time.timeScale = 1;
    }

    public void LoadMenu()
    {
        Time.timeScale = 1;

        SceneManager.LoadScene(Data.Scene.Menu);
    }

    public void SignButtons()
    {
        _buttonContinue.onClick.AddListener(ContinueGame);
        _buttonContinue.onClick.AddListener(() => _soundTrigger.PlaySound());

        _buttonMenu.onClick.AddListener(LoadMenu);
        _buttonMenu.onClick.AddListener(() => _soundTrigger.PlaySound());
    }

    private void OnDisable()
    {
        Time.timeScale = 1;
    }
}