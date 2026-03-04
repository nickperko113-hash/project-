using UnityEngine;
using System.Collections.Generic;

public class loop : MonoBehaviour
{
    public string[] strings;
    public List<int> randNumbers = new List<int>();
    private int counter;
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha9))
        {
            int randNum = Random.Range(1, 101);
            randNumbers.Add(randNum);
        }    
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            Debug.Log(strings[0]);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Debug.Log(strings[1]);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            Debug.Log(strings[2]);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            counter = counter + 1;
        }
        if(Input.GetKeyDown(KeyCode.K))
        {
            counter = counter - 1;
        }
        if(Input.GetKeyDown(KeyCode.Backspace))
        {
            for (int i = 0; i < counter; i++)
            {
                Debug.Log("6 vs the 7");
            }
        }
    }

}
