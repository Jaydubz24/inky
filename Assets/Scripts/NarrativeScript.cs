using Ink.Runtime;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class InkScript : MonoBehaviour
{

    public TextAsset inkJSON;
    private Story story;

    public Text textPrefab;
    public Button buttonPrefab;
    





    // Start is called before the first frame update
    void Start()
    {
        story = new Story(inkJSON.text); //begin story
        refreshUI();

    }

    void refreshUI()
    {
        eraseUI();
        Text storyText = Instantiate(textPrefab) as Text;
        storyText.text = loadStoryChunk();
        storyText.transform.SetParent(this.transform, false);


        foreach (Choice choice in story.currentChoices) //iterate through choices
        {
            Button choiceButton = Instantiate(buttonPrefab) as Button; //create new button
            Text choiceText = buttonPrefab.GetComponentInChildren<Text>(); //find text in the child
            choiceText.text = choice.text; //change child text to current choice
            choiceButton.transform.SetParent(this.transform, false);

            choiceButton.onClick.AddListener(delegate {
                chooseStoryChoice(choice); //lets us click the button to progress story
            });
        }

    }
    void eraseUI()
    {
        for (int i = 0; i < this.transform.childCount; i++)
        {
            Destroy(this.transform.GetChild(i).gameObject);
        }
    }



    void chooseStoryChoice(Choice choice)
    {
        story.ChooseChoiceIndex(choice.index); //choose choice
        refreshUI(); //choice refresh ui
    }

    // Update is called once per frame
    void Update()
    {

    }
    string loadStoryChunk()
    {
        string text = "";
        if (story.canContinue) //if theres more, load the rest of story
        {
            text = story.ContinueMaximally(); //loads more story
        }
        return text;
    }
}