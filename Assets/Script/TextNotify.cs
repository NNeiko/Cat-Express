using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class TextNotify : MonoBehaviour
{
    public TextMeshProUGUI notifyText;
    public float TextDuration = 3f;

    private Coroutine textCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(notifyText != null)
        {
            notifyText.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowNotify(string message, float duration = -1f)
    {
        if (notifyText == null) return;

        if (textCoroutine != null)
        {
            StopCoroutine(textCoroutine);
        }

        float ShowDuration = duration > 0 ? duration : TextDuration;
        textCoroutine = StartCoroutine(ShowTextCoroutine(message, ShowDuration));
    } 

    private IEnumerator ShowTextCoroutine(string message, float duration)
    {
        notifyText.text = message;
        notifyText.gameObject.SetActive(true);

        yield return new WaitForSeconds(duration);

        notifyText.gameObject.SetActive(false);
        textCoroutine = null;
    }
}
