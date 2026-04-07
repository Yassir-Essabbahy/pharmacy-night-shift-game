using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIButtonColorHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    [Tooltip("Drag the child text object here")]
    public TextMeshProUGUI buttonText;


    [Header("Hover Colors")]
    [Tooltip("The text color when hovered")]
    public Color hoverTextColor = Color.black;

    [Header("Sounds")]
    public AudioSource audioSource;
    public AudioClip audioClip;


    private Color normalTextColor;

    void Start()
    {
        if (buttonText != null) normalTextColor = buttonText.color;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonText != null) buttonText.color = hoverTextColor;
        audioSource.PlayOneShot(audioClip);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (buttonText != null) buttonText.color = normalTextColor;
    }
}
