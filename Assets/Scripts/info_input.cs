using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine;
using System.Linq;
using System.IO;

public class info_input : MonoBehaviour {

    public InputField input_id;
    public InputField input_session;
    public InputField input_run;
    public InputField input_debug;
    public Button submit;
    public GameObject info_object;
    public GameManager info;

    private static string id;
    private static string session;
    private static string run;
    private static string debug;

    void Start () {
        DontDestroyOnLoad(info_object);
        input_id.onEndEdit.AddListener(SubmitID);
        input_session.onEndEdit.AddListener(SubmitSession);
        input_run.onEndEdit.AddListener(SubmitRun);
        input_debug.onEndEdit.AddListener(SubmitDebug);
        Button button = submit.GetComponent<Button>();
        button.onClick.AddListener(SceneTransition);
    }

	void Update () {
		
	}

    private void SubmitID(string ID)
    {
        info.id = ID;

    }
    private void SubmitSession(string Session)
    {
        info.session = Session;
    }

    private void SubmitRun(string Run)
    {
        info.run = Run;
    }
    
    private void SubmitDebug(string Debug)
    {
        info.debug = Debug;
    }

    private void SceneTransition()
    {
        SceneManager.LoadScene("YMaze");
    }


}
