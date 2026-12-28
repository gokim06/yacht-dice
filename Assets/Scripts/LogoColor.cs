using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogoColor : MonoBehaviour
{
    [SerializeField]
    Image image;
    float timer;
    // Start is called before the first frame update
    void Start()
    {
        timer = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

            Color color = image.color;
            if (timer <= 1)
            {
                color.a = (1 - timer);
                image.color = color;
            }
            else if (4 <= timer && timer <= 5)
            {
                color.a = (timer - 4);
                image.color = color;
            }

        if(timer > 5.2)
        {
            SceneManager.LoadScene("Title");
        }

    }
}
