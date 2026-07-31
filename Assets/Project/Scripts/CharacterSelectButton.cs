using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectButton : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Button button;

    private CharacterData characterData;
    private PartyEditManager partyEditManager;

    public void Setup(CharacterData data, PartyEditManager manager)
    {
        characterData = data;
        partyEditManager = manager;

        if (iconImage != null && data.CharacterIconSprite != null)
        {
            iconImage.sprite = data.CharacterIconSprite;    // アイコン画像の差し替え
        }
    }

    private void OnClick()
    {
        if (partyEditManager != null && characterData != null)
        {
            partyEditManager.SelecteCharacter(characterData);
        }
    }

}
