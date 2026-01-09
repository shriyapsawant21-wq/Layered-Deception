using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class TypewriterText : MonoBehaviour
{
    public TextMeshProUGUI textUI;
    [TextArea(5, 10)]
    public string fullText;

    public float typingSpeed = 0.03f;
    public AudioSource typingAudio;

    Coroutine typingCoroutine;
    bool isTyping;

    void Start()
    {
        StartTyping();
    }

    public void StartTyping()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        isTyping = true;
        textUI.text = "";

        foreach (char c in fullText)
        {
            textUI.text += c;

            if (!char.IsWhiteSpace(c) && typingAudio != null)
                typingAudio.Play();

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    void Update()
    {
        if (!isTyping) return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            SkipTyping();
        }
    }

    public void SkipTyping()
    {
        if (!isTyping) return;

        StopCoroutine(typingCoroutine);
        textUI.text = fullText;
        isTyping = false;
    }
}

