using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject _winObject;
    [SerializeField] private GameObject _loseObject;
    [SerializeField] private TextMeshProUGUI _scoreText;

    private void Start()
    {
        if (_winObject == null || _loseObject == null || GameManager.Instance == null)
            return;

        _winObject.SetActive(GameManager.Instance.HasWon);
        _loseObject.SetActive(!GameManager.Instance.HasWon);

        _scoreText.text = $"Money Earned: ${GameManager.Instance.Points}";
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
