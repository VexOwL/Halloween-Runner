using UnityEngine;

public class StartBootstrap : MonoBehaviour
{
    private void Awake()
    {
        Application.targetFrameRate = 120;
    }
}