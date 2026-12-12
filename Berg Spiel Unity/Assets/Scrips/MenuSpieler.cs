using UnityEngine;
using UnityEngine.UI;

public class MenuSpieler : MonoBehaviour
{
    public SpriteRenderer quelle;
    private Image bild;

    void Awake()
    {
        bild = GetComponent<Image>();
    }

    void LateUpdate()
    {
        if (quelle.sprite != null)
            bild.sprite = quelle.sprite;
    }
}
