using System.Collections;
using UnityEngine;
using TMPro;

public class Dialogo : MonoBehaviour
{
    PlayerController player;

    [Header("Configuracion Dialogo: ")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private GameObject dialoguePressE;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject dialogueSkipHint;
    [SerializeField, TextArea(4,6)] private string[] dialogueLines;
    [SerializeField] public float tiempoEspera;

    [Header("Variables Locales")]
    private bool jugadorEnRango;
    private bool dialogueStart;
    private int lineIndex;
    private float holdTime;

    private const float HOLD_THRESHOLD = 0.5f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Personaje").GetComponent<PlayerController>();
        if (dialogueSkipHint != null)
            dialogueSkipHint.SetActive(false);
    }

    private void Update()
    {
        if (!jugadorEnRango) return;

        player.Quieto();

        if (!dialogueStart)
        {
            StartDialogue();
            return;
        }

        if (Input.GetKey(KeyCode.E))
        {
            holdTime += Time.deltaTime;

            if (holdTime >= HOLD_THRESHOLD)
            {
                SkipAllDialogue();
                return;
            }

            if (holdTime > 0.2f && dialogueSkipHint != null)
                dialogueSkipHint.SetActive(true);
        }
        else
        {
            if (holdTime > 0)
            {
                if (dialogueText.text != dialogueLines[lineIndex])
                {
                    StopAllCoroutines();
                    dialogueText.text = dialogueLines[lineIndex];
                    if (dialoguePressE != null)
                        dialoguePressE.SetActive(true);
                }
                else
                {
                    NextDialogueLine();
                }
            }

            holdTime = 0f;
            if (dialogueSkipHint != null)
                dialogueSkipHint.SetActive(false);
        }
    }

    private void StartDialogue()
    {
        dialogueStart = true;
        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);
        lineIndex = 0;
        StartCoroutine(ShowLine());
    }

    private void NextDialogueLine()
    {
        lineIndex++;
        if (dialoguePressE != null)
            dialoguePressE.SetActive(false);

        if (lineIndex < dialogueLines.Length)
        {
            StartCoroutine(ShowLine());
        }
        else
        {
            EndDialogue();
        }
    }

    IEnumerator ShowLine()
    {
        dialogueText.text = string.Empty;

        foreach (char ch in dialogueLines[lineIndex])
        {
            dialogueText.text += ch;
            yield return new WaitForSeconds(tiempoEspera);
        }
        if (dialoguePressE != null)
            dialoguePressE.SetActive(true);
    }

    private void SkipAllDialogue()
    {
        StopAllCoroutines();
        EndDialogue();
    }

    private void EndDialogue()
    {
        dialogueStart = false;
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
        player.Normalidad();
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Personaje"))
        {
            jugadorEnRango = true;
        }
    }
}
