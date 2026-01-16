using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
//using UnityEngine.UIElements;

public class ButtonSelect : MonoBehaviour
{
    public Transform spownPoint;
    public GameObject arnval;
    public GameObject strarf;
    public List<Button> buttons; // Inspectorで登録
    private int currentIndex = 0;
    GameObject nowButton = null;
    GameObject character = null;

    void Start()
    {
        if (buttons.Count == 0) return;
        SelectButton(currentIndex);
        //Cursor.visible = false;
    }

    void Update()
    {
        if (buttons.Count == 0) return;
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {

            currentIndex = (currentIndex - 1 + buttons.Count) % buttons.Count;
            SelectButton(currentIndex);
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            currentIndex = (currentIndex + 1) % buttons.Count;
            SelectButton(currentIndex);
        }

        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    buttons[currentIndex].onClick.Invoke();
        //}
    }

    void SelectButton(int index)
    {

        if (index >= 0 && index < buttons.Count)
        {
            if(nowButton != null)
            {
                nowButton.transform.localScale = new Vector3(1f, 1f, 1f);
            }

            EventSystem.current.SetSelectedGameObject(buttons[index].gameObject);
            nowButton = buttons[index].gameObject;
            nowButton.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);

            SpawnViewCharacter(buttons[index].name);
            CreateNet.SelectedCharacter = buttons[index].name;

            //// すべてのボタンの枠を非表示にする
            //for (int i = 0; i < buttons.Count; i++)
            //{
            //    Transform highlight = buttons[i].transform.Find("Highlight");
            //    if (highlight != null)
            //        highlight.gameObject.SetActive(false);
            //}

            //// 選択中のボタンの枠だけ表示する
            //Transform selectedHighlight = buttons[index].transform.Find("Highlight");
            //if (selectedHighlight != null)
            //    selectedHighlight.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogError($"Invalid button index: {index}");
        }
    }

    void SpawnViewCharacter(string name)
    {
        if (character != null)
        {
            Destroy(character);
        }
        switch (name)
        {
            case "Arnval":
                character = Instantiate(arnval, spownPoint.position, spownPoint.rotation);
                character.transform.localScale = new Vector3 (1.5f, 1.5f, 1.5f);
                break;
            case "Strarf":
                character = Instantiate(strarf, spownPoint.position, spownPoint.rotation);
                character.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
                break;
            default:
                break;
        }
    }
}
