using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ZoneOptions : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // There is probably most definitely a better way to do this that I will work on later


    //Level 1 is int 2 in the build index -- there are currently 4 levels
    public void Option1()
    {
        SceneManager.LoadScene(2);
    }

    public void Option2()
    {
        SceneManager.LoadScene(3);
    }

    public void Option3()
    {
        SceneManager.LoadScene(4);
    }

    public void Option4()
    {
        SceneManager.LoadScene(5);
    }
}
