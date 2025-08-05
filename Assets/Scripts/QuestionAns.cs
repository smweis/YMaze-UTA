using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuestionAns : MonoBehaviour
{

    public Text answerText;
    public GameObject questionTrigger;
    public string question = "Do you remember which turn you have taken?";
    private bool answered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == questionTrigger && !answered)
        {
            answerText.text = question;
            answered = false;
        }
    }
}
