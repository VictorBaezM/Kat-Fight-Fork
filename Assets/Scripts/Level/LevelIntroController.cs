using UnityEngine;

public class LevelIntroController : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private HUDController hudController;

    private bool _introComplete;

    public void OnCopDialogueEnded()
    {
        if (_introComplete) return;
        _introComplete = true;

        if (hudController != null)
            hudController.StartTimer();
    }

    public bool IsIntroComplete => _introComplete;
}