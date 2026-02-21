using UnityEngine;

public class StartButton : MonoBehaviour
{
    public void OnStartClicked()
    {
        GameManager.Instance.StartGame();
        gameObject.SetActive(false); // Hide button after clicking
    }
}
