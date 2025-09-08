using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class LoadingController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(waitForLoading(1f));
    }

    IEnumerator waitForLoading(float time)
    {
        yield return new WaitForSeconds(time);
        ShowMainScene();
    }

    void ShowMainScene()
    {
        SceneManager.LoadScene("SampleScene");
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
