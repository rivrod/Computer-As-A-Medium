using TMPro;
using UnityEngine;
using System.Collections;
public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText;
    public string[] dialogues =
    {
"Hey, Fluttershy!",
"Make sure you know how to shoot, press F.",
"Goodluck!"
};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    // Update is called once per frame
    void Update()
    {
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(ShowDialogue());
        }
    }
    IEnumerator ShowDialogue()
    {
        for (int i = 0; i < dialogues.Length; i++)
        {
            dialogueText.text = dialogues[i];
            //dialogueText.text = dialogues[0];
            //dialogueText.text = "Hey, Fluttershy!";
            //second time
            //dialogueText.text = dialogues[1];
            //dialogueText.text = "Make sure you know how to shoot, press F.";
            //third time
            //dialogueText.text = dialogues[2];
            //dialogueText.text = "Goodluck!";
            yield return new WaitForSeconds(3f);
        }
        dialogueText.text = "";
    }
}
