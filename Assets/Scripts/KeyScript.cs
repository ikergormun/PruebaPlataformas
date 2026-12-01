using TMPro;
using UnityEngine;

public class KeyScript : MonoBehaviour
{
    [SerializeField] private TMP_Text finishText;
    private bool isFinish = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (finishText != null)
        {
            finishText.text = "";
        }
        isFinish = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)


    {
        Debug.Log("Hello");
        if (collision.gameObject.tag == "Key")
        {
            Finish();

            if(isFinish == true)
            {
                Destroy(collision.gameObject);
            }
        }
    }

    void Finish()
    {
        isFinish = true;
        if (finishText != null)
        {
            finishText.text = "FINISH";
            Debug.Log("¡FINISH!");
        }
    }
}
