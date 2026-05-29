using UnityEngine;
using UnityEngine.InputSystem;

public class PuzzleSceneManager : MonoBehaviour
{
    void Start()
    {
        GameManager.Instance.GetComponent<PlayerInput>().SwitchCurrentActionMap("Puzzle");
    }
}
