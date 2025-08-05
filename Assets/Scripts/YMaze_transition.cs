using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System;
using System.Linq;
using System.Collections;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityStandardAssets.Characters.FirstPerson;


public class YMaze_transition : MonoBehaviour {
    
    // Number of environments is HARD CODED AT 2 right now.
    public int num_of_envirs = 2;
    //TIMING PARAMETER DEFAULTS
    private float waitseconds = 17f;
    public float moveTime = 5.0f;
    public float rotationTime = 10f;
    public float initialFixationTime = 17f;
    public float startPause = 3f;
    public float probe_max_time = 30f;
    public float probe_turn_stamp = 0f; // This needs to include the moveTime as well as time to respond.
    public float endPause = 1f;
    public float moveSpeed = 0f;
    public float dispTime = 5f;
    private int consecutive_trial_num = 5;
    private string center_button = "g";
    
    //get the environments;
    public GameObject Right_Env;
    public GameObject Left_Env; 
    private List<GameObject> envirs = new List<GameObject>();

    // object positions
    private List<Vector3> objLoc = new List<Vector3>();

    //get the FPS controller
    public UnityStandardAssets.Characters.FirstPerson.FirstPersonController controller;
    //UI
    public Image blackscreen;
    public Text text;
    public Text query_text;
    public Text start_text;
    public Text cross_text;
    public Text dir_text;
    public Text probe_text;
    public Text probe_end_text;

    //Session information
    private string id;
    private string session;
    public string run;
    private string debug;

    //write file
    TextWriter data;
    TextWriter coordinates;
    TextWriter dvals;
    TextWriter ts;

    //get Camera
    private Camera m_Camera;

    //initialize variables
    private int correct_trials_counter = 0;
    private int trials_counter = 0;
    private int envir_num = 0;
    private bool trial_switch = true;
    private bool probe = false;
    private string turn = "";
    private int block = 0;
    private int complete = 0;

    //for recording coordinates
    private float record_time;
    private float probetimeStamp;
    private float record_time_interval = .1f;   //how often the distance and position is recorded.
    private float currentRotationTime = 0f;
    public float DispValue = 0f;
    public float totalprobetime = 0f;
    List<float> nfb = new List<float>();

    bool start = true;
    bool start_scanner = false;

    //starting locations and orientations
    private Vector3 start_loc1 = new Vector3(36f, 0.0f, 22f);
    private Vector3 start_loc2 = new Vector3(0f, 0.0f, -34f);
    private Vector3 start_loc3 = new Vector3(-36.82f, 0.0f, 22f);

    private Vector3 Ori1 = new Vector3(0.0f, -120.0f, 0.0f);
    private Vector3 Ori2 = new Vector3(0.0f, 0.0f, 0.0f);

    private Vector3 endP = new Vector3(-45f, 0.0f, 28f);
    private Vector3 cen1 = new Vector3(0.0f, 0.0f, 2.0f);


    private Rigidbody rb;

    // For neurofeedback object renderer
    private Renderer nfb_rend;
    private Renderer env_rend;
    public Material[] newMaterials;
    public string[] materialNames;

    //Creates a UdpClient
    UdpClient receivingUdpClient;
    IPEndPoint RemoteIpEndPoint;

    ResourceLoader loader;
    GameObject obj;

    public DateTime initial_timestamp;
    public DateTime start_timestamp;
    public DateTime probe_timestamp;
    public float start_secs;
    public float trial1begin_secs;
    public float trialbegin_secs;
    public float fixation_end_secs;
    public float probe_end_secs;

    // Use this for initialization
    void Start () {
        
        // Get session info
        Debug.Log(Time.realtimeSinceStartup);
        initial_timestamp = System.DateTime.Now;

        GameManager info = GameObject.Find("GameManager").GetComponent<GameManager>();
        ResourceLoader loader = GameObject.Find("MyController").GetComponent<ResourceLoader>();

        id = info.id;
        session = info.session;
        run = info.run;
        debug = info.debug;

        // For Debug, timings shorten up a lot.
        if (debug == "d")
        {
            waitseconds = 1f;
            moveTime = 2f;
            rotationTime = 1f;
            startPause = 1f;
            initialFixationTime = 4f;
            consecutive_trial_num = 2;
            probe_max_time = 10f;
        }

        //save realtime since startup
        record_time = Time.realtimeSinceStartup;
        probetimeStamp = probe_max_time + 1f;
        // Some useful variables
        rb = GetComponent<Rigidbody>();
        m_Camera = Camera.main;
    
        //Setup and wait for scanner
        blackscreen.enabled = true;
        bool waiting = true;
        start_text.text = "Waiting for scanner...";
        start_text.enabled = true;
        start_scanner = true;

        // OpenNFT Port
        receivingUdpClient = new UdpClient(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 1234));
        receivingUdpClient.BeginReceive(ReceiveCallback, receivingUdpClient);
        
        //Modify objects and materials
        // Material newMat = Resources.Load<Material>("Materials/Nature_Env-[0017_IndianRed]");
        
        // Material[] newMats = env_rend.materials;
        // newMats[5] = newMat;
        // env_rend.materials = newMats;

        // // Changing the color of a material that doesn't have a legacy shader. 
        // env_rend.materials[6].SetColor("_Color", Color.HSVToRGB(.33f,1.0f,.5f));

        // Get 6 objects and place them in correct locations
        objLoc.Add(new Vector3(-21.5f, 8.5f, -48f));
        objLoc.Add(new Vector3(17.2f, 8.5f, -48f));
        objLoc.Add(new Vector3(-58.2f, 8.5f, 10.5f));
        objLoc.Add(new Vector3(-32.6f, 8.5f, 41.5f));
        objLoc.Add(new Vector3(35.7f, 8.5f, 44.7f));
        objLoc.Add(new Vector3(59f, 8.5f, 13.4f));

        // Randomize order of environment presentation
        GameObject[] all_envirs = new GameObject[num_of_envirs];

        int randomization = UnityEngine.Random.Range(1, 4);

        if (randomization == 1) 
        {
            all_envirs[0] = Left_Env;
            all_envirs[1] = Right_Env;
        }
        if (randomization == 2)
        {
            all_envirs[0] = Left_Env;
            all_envirs[1] = Left_Env;
        }
        if (randomization == 3)
        {
            all_envirs[0] = Right_Env;
            all_envirs[1] = Right_Env;
        }
        if (randomization == 4)
        {
            all_envirs[0] = Right_Env;
            all_envirs[1] = Left_Env;
        }
        
        // Add all the envirs into a list containing all the scenes
        for (int i = 0; i < num_of_envirs; i++)
        {
            envirs.Add(all_envirs[i]);
        }
        
        materialNames = File.ReadAllLines("C:/Users/RT-fMRI/Desktop/YMaze_SourceCode/YMaze/YMaze/Assets/MaterialLists/MaterialList_Unused_00.txt");

        // THIS is code for how we can change the color of a material. 
        nfb_rend = GameObject.Find("FeedbackWall").GetComponent<Renderer>();
        nfb_rend.material.SetColor("_TintColor", Color.HSVToRGB(0.33f,0.0f,.5f));

        // Behavioral data saved
        string path = "data" + Path.DirectorySeparatorChar + "YMazePreference_" + id + ".tsv";
        if (!File.Exists(path)) { 
            data = new StreamWriter(path, true);
            data.WriteLine("ID" + "\t" + "Session" + "\t" + "Run" + "\t" + "MazeName" + "\t" + "Block" + "\t" + "TrialType" + "\t" + "TrialNumber" + "\t" + "Outcome", "\t", "Time");       
            data.Flush();
        }
        else 
        {
            data = new StreamWriter(path, true);
        }

        path = "data" + Path.DirectorySeparatorChar + "Timestamps_" + id + ".tsv";
        if (!File.Exists(path)) { 
            ts = new StreamWriter(path, true);
            ts.WriteLine("Start Time" + "\t\t" + "Initial Wait Time" + "\t" + "Trial_Start" + "\t" + "Trial_End" + "\t" + "Probe_Trial_End" + "\t" + "Probe Input Time");       
            ts.Flush();
        }
        else 
        {
            ts = new StreamWriter(path, true);
        }

        // Coordinates saved
        path = "data" + Path.DirectorySeparatorChar + "coordinates_" + id + ".tsv";
        if (!File.Exists(path)) { 
            coordinates = new StreamWriter(path, true);
            coordinates.WriteLine("ID" + "\t" + "Session" + "\t" + "Run" + "\t" + "Environment" + "\t" + "Block" + "\t" + "Trial Counter" + 
                                    "\t" + "Environment" + "\t" + "Cummulative_Time" + "\t" + "X" + "\t" + "Z" + "\t" + "rotation");
            coordinates.Flush();
        }
        else 
        {
            coordinates = new StreamWriter(path, true);
        }

        // Display values saved
        path = "data" + Path.DirectorySeparatorChar + "DispValues_" + id + ".tsv";  
        if (!File.Exists(path)) {
            dvals = new StreamWriter(path, true); //id, session, run, env_name, block, trial_counter
            dvals.WriteLine("ID" + "\t" + "Session" + "\t\t" + "Run" + "\t\t" + "Timestamp" + "\t\t" + "DispValues");
            dvals.Flush();
        }
        else 
        {
            dvals = new StreamWriter(path, true);
        }
        controller.m_MouseLook.XSensitivity = 0.0f;

    }
    // Updater
	
	// Update is called once per frame
	void Update () {
		if (envir_num == num_of_envirs)
        {
            data.Close();
            coordinates.Close();
            dvals.Close();
            Debug.Log("Experiment finished!");
            
            /*if (Application.isEditor)
            {
                EditorApplication.isPlaying = false;
            }
            else {
                Application.Quit();
            }*/
            
        }

        if (Input.GetMouseButtonDown(0))
        {
            Time.timeScale = 1.0f;
        }

        if (Time.realtimeSinceStartup - record_time > record_time_interval)
        {
            SaveCoordinates();
            record_time = Time.realtimeSinceStartup;
        }
        
        // Incorporate neurofeedback (DispValue) into feedbackwall
        if (probe)
        {
            nfb_rend.material.SetColor("_TintColor", Color.HSVToRGB(0.33f,0.0f,.5f));
        }
        else
        {
            nfb_rend.material.SetColor("_TintColor", Color.HSVToRGB(0.33f,DispValue,.5f));
        }
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }

        if (start == true)
        {
            InitializeEnvironment(envir_num,obj);
            start = false;
        }

        if (Input.GetKeyDown("t") && start_scanner == true)
        {   
            start_timestamp = System.DateTime.Now;
            start_secs = Time.realtimeSinceStartup;
            Debug.Log(System.DateTime.Now);
            Debug.Log(Time.realtimeSinceStartup);

            start_text.enabled = false;
            StartCoroutine(WaitSeconds_ChangeEnvir(initialFixationTime));
            start_scanner = false;
        }

        if (transform.position == cen1 && probe)
        {
            controller.m_MouseLook.XSensitivity = 2f;
        }
        if((Time.realtimeSinceStartup - probetimeStamp < probe_max_time) && transform.position == cen1 && probe && Input.GetKeyDown(center_button))
        {
            //controller.GetComponent<MouseLook>().XSensitivity = 2.0f;
            //float centertimestamp = Time.realtimeSinceStartup;
            StartCoroutine(ProbeMoveDirection(moveTime));
        }

        if((Time.realtimeSinceStartup - probetimeStamp > probe_max_time) && probe && transform.position == cen1)
        {
            StartCoroutine(ProbeTimeExpired());
        }
    }

    void InitializeEnvironment(int env, GameObject obj)
    {
        block++; 

        ResourceLoader loader = GameObject.Find("MyController").GetComponent<ResourceLoader>();
        //MaterialLoader mloader = GameObject.Find("MyController").GetComponent<MaterialLoader>();

        int init = env * 6;
        int end = (env + 1) * 6;
        int loc_counter = 0;

        for (int i = init; i < end; i++)
        {
            obj = GameObject.Find(loader.objectList[i]);
            obj.transform.position = objLoc[loc_counter];
            obj.transform.LookAt(new Vector3(0, obj.transform.position.y, obj.transform.position.z));
            loc_counter++;
        }

        // Deactivate old objects. 
        if (env > 0)
        {
            int init_old = (env-1) * 6;
            int end_old = env*6;
            
            for (int i = init_old; i < end_old; i++)
            {
                obj = GameObject.Find(loader.objectList[i]);
                obj.transform.position = new Vector3(-1000f,-1000f,-1000f);
            }

            envirs[env-1].SetActive(false);
        }

        /*List<Material> loadedMaterials = new List<Material>();
        foreach (string materialName in materialNames)
        {
            Material loadedMaterial = Resources.Load<Material>("Materials/" + materialName);
            loadedMaterials.Add(loadedMaterial);
        }

        for(int i=0; i<6; i=i+3)
        {
            Material[] newMats = env_rend.materials;
            newMats[1] = loadedMaterials[i];
            newMats[3] = loadedMaterials[i+1];
            newMats[5] = loadedMaterials[i+2];
            env_rend.materials = newMats;
        }*/

        envirs[env].SetActive(true);
        controller.m_WalkSpeed = 0.0f;
        env_rend = envirs[env].GetComponent<Renderer>();
    }

    void materialChanger()
    {
        string[] materialNames = File.ReadAllLines("C:/Users/RT-fMRI/Desktop/YMaze_SourceCode/YMaze/YMaze/Assets/ObjectLists/MaterialList.txt");

        List<Material> loadedMaterials = new List<Material>();
        
        foreach (string materialName in materialNames)
        {
            Material loadedMaterial = Resources.Load<Material>("Materials/" + materialName);
            loadedMaterials.Add(loadedMaterial);
        }

        Debug.Log("assigning materials");
        Material[] newMats = env_rend.materials;
        for(int i=0; i<10; i = i+3){
        newMats[1] = loadedMaterials[i];
        newMats[3] = loadedMaterials[i+1];
        newMats[5] = loadedMaterials[i+2];
        env_rend.materials = newMats;
        }
    }  

    
    void ReceiveCallback(IAsyncResult ar)
    {
        var receivingUdpClient = (UdpClient)ar.AsyncState;
        var remoteEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 1234);
        Byte[] buffer = receivingUdpClient.EndReceive(ar, ref remoteEP);
        float receivedFloat = BitConverter.ToSingle(buffer, 0);
        if(receivedFloat <= 1 ){
            DispValue = receivedFloat;
        }
        Debug.Log("Received data: " + DispValue);

        receivingUdpClient.BeginReceive(ReceiveCallback, receivingUdpClient);
        nfb.Add(DispValue);
        //StartCoroutine(ChangeShader(nfb));
        SaveDispValues(DispValue);
    }


    void OnTriggerEnter(Collider col)
    {   
        if (trial_switch == true)
        {   
            if (correct_trials_counter < consecutive_trial_num) // before subs do the probe trial
            {              
                if (col.gameObject.name == "Correct")
                {
                    trial_switch = false;
                    Debug.Log("Correct!");
                    //correct.Play();
                    correct_trials_counter++;
                    trials_counter++;
                    if (correct_trials_counter >= consecutive_trial_num)
                    {
                        StartCoroutine(WaitSeconds_TeleWrong(waitseconds));
                        SaveTimeStamps();
                    }
                    else
                    {
                        StartCoroutine(WaitSeconds_TeleStart(waitseconds));
                        SaveTimeStamps();
                    }
                    SaveResponse(envirs[envir_num].name.ToString(), block, "Learning", trials_counter, "Correct");
                }
                else if (col.gameObject.name == "Wrong" || col.gameObject.name == "Start")
                {
                    trial_switch = false;
                    Debug.Log("Wrong!");
                    //wrong.Play();
                    correct_trials_counter = 0;
                    trials_counter++;   
                    
                    StartCoroutine(WaitSeconds_TeleStart(waitseconds));
                    SaveResponse(envirs[envir_num].name.ToString(), block, "Learning", trials_counter, "Correct");
                }
            }
            else //after subs do the probe trial
            {
                if (col.gameObject.name == "Correct" || col.gameObject.name == "Wrong" || col.gameObject.name == "Start")
                {
                    trials_counter++;
                    trial_switch = false;
                    Debug.Log("Change Environment!");
                    //save response
                    if (col.gameObject.name == "Correct")
                    {
                        SaveResponse(envirs[envir_num].name.ToString(), block, "Probe", trials_counter, "Correct");
                    }
                    else if (col.gameObject.name == "Wrong")
                    {
                        SaveResponse(envirs[envir_num].name.ToString(), block, "Probe", trials_counter, "Wrong");
                    }
                    else if (col.gameObject.name == "Start")
                    {
                        SaveResponse(envirs[envir_num].name.ToString(), block, "Probe", trials_counter, "Start");
                    }
                    
                    StartCoroutine(Probe_Adjust());

                }

            }
        }
    }

    
    void Teleport(string loc)
    {
        trial_switch = true;
        if (loc == "Start")

        {
            
            if (envirs[envir_num] == Right_Env) 
            {
                transform.position = start_loc1;
                transform.eulerAngles = Ori1;
                controller.Mousereset();
                turn = "right";
                StartCoroutine(AutoWalk(start_loc1, cen1, endP, turn, moveTime, rotationTime, startPause, endPause));
            }

            else 
            {
                transform.position = start_loc2;
                transform.eulerAngles = Ori2;
                controller.Mousereset();
                turn = "left";
                StartCoroutine(AutoWalk(start_loc2, cen1, endP, turn, moveTime, rotationTime, startPause,endPause));
            }
        }

        else // when subs completed 5 trials in a row correctly, teleport them to wrong location
        {   

            if (envirs[envir_num] == Right_Env)
            {
                transform.position = start_loc2;
                transform.eulerAngles = Ori2;
                controller.Mousereset();
                probe = true;
                StartCoroutine(ProbeAutoWalkCenter(start_loc2, cen1, moveTime, startPause));


            }
            else 
            {
                transform.position = start_loc1;
                transform.eulerAngles = Ori1;
                controller.Mousereset();
                probe = true;
                StartCoroutine(ProbeAutoWalkCenter(start_loc1, cen1, moveTime, startPause));
            }
           
        }
    }

    IEnumerator WaitSeconds_TeleStart(float seconds)
    {
        trialbegin_secs = Time.realtimeSinceStartup - start_secs;
        Debug.Log(Time.realtimeSinceStartup - start_secs);
        controller.m_WalkSpeed = 0.0f;
        yield return StartCoroutine(Show_Fixation_Cross(seconds));
        Teleport("Start");
        //controller.m_WalkSpeed = 10.0f;
    }

    IEnumerator WaitSeconds_TeleWrong(float seconds)
    {
        yield return StartCoroutine(ProbeDisplay());
        trialbegin_secs = Time.realtimeSinceStartup  - start_secs;
        Debug.Log(Time.realtimeSinceStartup - start_secs);
        controller.m_WalkSpeed = 0.0f;
        yield return StartCoroutine(Show_Fixation_Cross(seconds));
        Teleport("Wrong");
        //controller.m_WalkSpeed = 10.0f;
    }

    IEnumerator AutoWalk(Vector3 startPoint, Vector3 Center, Vector3 endPoint, string turn, float moveTime, float rotationTime, float startPause, float endPause)
    {
        trialbegin_secs = Time.realtimeSinceStartup  - start_secs;
        float timeElapsed = 0f;
        float duration = moveTime; // Duration of the movement

        yield return new WaitForSeconds(startPause);

        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            // Move the object from the starting point to the destination point
            transform.position = Vector3.Lerp(startPoint, Center, timeElapsed / duration);

            yield return null;
        }
        Debug.Log(turn);
        if(turn == "left" && transform.position == cen1){
            yield return StartCoroutine(TurnLeft(rotationTime));
        }
        if(turn == "right" && transform.position == cen1){
            yield return StartCoroutine(TurnRight(rotationTime));
        }

        timeElapsed = 0f;
        
        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            // Move the object from the starting point to the destination point
            transform.position = Vector3.Lerp(Center, endPoint, timeElapsed / duration);

            yield return null;
        }

        yield return new WaitForSeconds(endPause);
        
    }

    IEnumerator ProbeAutoWalkCenter(Vector3 startPoint, Vector3 Center, float moveTime, float startPause)
    {
        probetimeStamp = Time.realtimeSinceStartup;
        Debug.Log(probetimeStamp - start_secs);
        controller.m_WalkSpeed = moveSpeed;
        float timeElapsed = 0f;
        float duration = moveTime; // Duration of the movement
        yield return new WaitForSeconds(startPause);
        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            // Move the object from the starting point to the destination point
            transform.position = Vector3.Lerp(startPoint, Center, timeElapsed / duration);
            yield return null;
        }      
    }

    IEnumerator ProbeMoveDirection(float duration)
    {
        float diff;
        controller.m_WalkSpeed = 0.0f;
        float dir = transform.eulerAngles.y;
        totalprobetime = startPause + probe_max_time + 2f + endPause;

        if((dir>30f && dir<90f) || (dir>270f && dir<330f) || (dir>150f && dir<210f))
        {
            diff = 60f - (dir%120);
            complete = 1;
            if (diff>=0)
            {
                probe_timestamp = System.DateTime.Now;
                yield return StartCoroutine(ProbeTurnRight(1f, diff));
                probe = false;
            }
            else
            {
                probe_timestamp = System.DateTime.Now;
                yield return StartCoroutine(ProbeTurnLeft(1f, Math.Abs(diff)));
                probe = false;
            }
        }
        else
        {   
            bool waiting = true;
            dir_text.text = "Invalid direction! Please face down one of the paths and try again.";
            dir_text.enabled = true;
            yield return new WaitForSeconds(dispTime); 
            dir_text.enabled = false;
            Debug.Log("Invalid Direction");
        }
        
    }

    IEnumerator ProbeTimeExpired()
    {
        bool waiting = true;
        blackscreen.enabled = true;
        probe_text.text = "Sorry - time's up! Try to respond faster next time.";
        probe_text.enabled = true;
        yield return new WaitForSeconds(dispTime);
        probe_text.enabled = false;
        blackscreen.enabled = false;

        trials_counter++;
        trial_switch = false;
        StartCoroutine(Probe_Adjust());
    }

    IEnumerator Probe_Adjust()
    {
        yield return ProbeEndWait(probe_max_time - (probe_turn_stamp + moveTime));
        Debug.Log(Time.realtimeSinceStartup - start_secs);
        probe_end_secs = Time.realtimeSinceStartup  - start_secs;
        SaveTimeStamps();
        correct_trials_counter = 0;
        envir_num++;
        start = true;
        StartCoroutine(WaitSeconds_ChangeEnvir(initialFixationTime));
        probe = false;
    }

    IEnumerator ProbeDisplay()
    {
        controller.m_WalkSpeed = 0.0f;
        blackscreen.enabled = true;
        bool waiting = true;
        cross_text.text = "Find the goal! Look around with index and middle fingers. When you think are facing the goal, press the ring finger button!";
        cross_text.enabled = true;
        yield return new WaitForSeconds(dispTime); 
        blackscreen.enabled = false;
        cross_text.enabled = false;
    }

    IEnumerator ProbeEndWait(float duration)
    {
        
        controller.m_WalkSpeed = 0.0f;
        blackscreen.enabled = true;
        bool waiting = true;
        probe_end_text.text = "Task completed! Waiting for the next run to begin.";
        probe_end_text.enabled = true;
        yield return new WaitForSeconds(duration);
        probe_end_text.enabled = false;
    }

    IEnumerator ProbeTurnRight(float duration, float difference)
    {
        float i = 0;
        float yRotation;
        float initialRotation = transform.eulerAngles.y;
        while (i < 1)
        {
            probe_turn_stamp = (Time.realtimeSinceStartup - probetimeStamp) + 5.6f;
            i += Time.deltaTime / 4.4f;
            yRotation = Mathf.Lerp(initialRotation, initialRotation+difference, i);

            if (transform.eulerAngles.y > 360)
            {
                transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y - 360, transform.eulerAngles.z);
            }
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, yRotation, transform.eulerAngles.z);
            
            yield return null;
        }
        StartCoroutine(SmoothLerp(moveTime));
    }

    IEnumerator ProbeTurnLeft(float duration, float difference)
    {
        float i = 0;
        float yRotation;
        float initialRotation = transform.eulerAngles.y;
        while (i < 1)
        {
            probe_turn_stamp = Time.realtimeSinceStartup - probetimeStamp;
            i += Time.deltaTime / 4.4f;
            yRotation = Mathf.Lerp(initialRotation, initialRotation-difference, i);

            if (transform.eulerAngles.y > 360)
            {
                transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y - 360, transform.eulerAngles.z);
            }
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, yRotation, transform.eulerAngles.z);
            
            yield return null;
        }
        StartCoroutine(SmoothLerp(moveTime));
    }

    IEnumerator SmoothLerp (float time)
    {
        Vector3 startingPos  = transform.position;
        Vector3 finalPos = transform.position + (transform.forward * 55);
        float elapsedTime = 0;
         
        while (elapsedTime < time)
        {
            transform.position = Vector3.Lerp(startingPos, finalPos, (elapsedTime / time));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        Debug.Log(probe_turn_stamp);
        //yield return new WaitForSeconds(totalprobetime - probe_turn_stamp);
        StartCoroutine(ProbeEndWait(probe_max_time - (probe_turn_stamp + 3f)));
    }

    IEnumerator TurnLeft(float duration)
    {
        float i = 0;
        float yRotation;
        float initialRotation = transform.eulerAngles.y;
        while (i < 1)
        {
            i += Time.deltaTime / 4.4f;
            yRotation = Mathf.Lerp(initialRotation, initialRotation-60, i);

            if (transform.eulerAngles.y > 360)
            {
                transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y - 360, transform.eulerAngles.z);
            }
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, yRotation, transform.eulerAngles.z);
            
            yield return null;
        }
    }
    
    IEnumerator TurnRight(float duration)
    {
        float i = 0;
        float yRotation;
        float initialRotation = transform.eulerAngles.y;
        while (i < 1)
        {
            i += Time.deltaTime / 4.4f;
            yRotation = Mathf.Lerp(initialRotation, initialRotation+60, i);
            if (transform.eulerAngles.y > 360)
            {
                transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y - 360, transform.eulerAngles.z);
            }
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, yRotation, transform.eulerAngles.z);

            yield return null;
        }
    }

    IEnumerator WaitSeconds_ChangeEnvir(float seconds)
    {      
        controller.m_WalkSpeed = 0.0f;
        blackscreen.enabled = true;
        bool waiting = true;
        cross_text.text = "New Environment Loading -- Get Ready!";
        cross_text.enabled = true;

        yield return new WaitForSeconds (7);
        start_secs += 10;
        cross_text.text = "3";
        yield return new WaitForSeconds (1);
        cross_text.text = "2";
        yield return new WaitForSeconds (1);
        cross_text.text = "1";
        yield return new WaitForSeconds (1);    
        Debug.Log(0.00); 
        cross_text.text = "+";
        yield return new WaitForSeconds (17);   
        cross_text.enabled = false;
        blackscreen.enabled = false;

        Debug.Log(Time.realtimeSinceStartup - start_secs);
        trial1begin_secs = Time.realtimeSinceStartup  - start_secs;
        fixation_end_secs = trial1begin_secs;
        Debug.Log(trial1begin_secs);
        Teleport("Start");

        //controller.m_WalkSpeed = 10.0f;
    }

    IEnumerator Show_Fixation_Cross(float seconds)
    {
        controller.m_WalkSpeed = 0.0f;
        blackscreen.enabled = true;
        bool waiting = true;

        cross_text.text = "+";
        cross_text.enabled = true;
        yield return new WaitForSeconds(seconds);
        cross_text.enabled = false;
        blackscreen.enabled = false;
        
        fixation_end_secs = Time.realtimeSinceStartup  - start_secs;
        Debug.Log(Time.realtimeSinceStartup - start_secs);
        //timestamp1 = Time.time;
    }

    /* save the performance trial by trial*/
    void SaveResponse(string env_name, int block, string trial_type, int trials_counter, string outcome)
    {   
        System.DateTime dt = DateTime.Now;
        string date = dt.ToString("yyyy-MM-dd-hh-mm-ss");
        string outResponse = id + "\t" + session + "\t" + run + "\t" + env_name + "\t" + block + "\t" + trial_type + "\t" + trials_counter + "\t" + outcome + "\t" + date;
        data.WriteLine(outResponse);
        data.Flush();
    }

    void SaveCoordinates()
    {
        string outResponse = id + "\t" + session + "\t" + run + "\t" + envirs[envir_num].name.ToString() + "\t" + block + "\t" + trials_counter + "\t" + Time.realtimeSinceStartup.ToString() + "\t" + 
                            transform.position.x.ToString() + "\t" + transform.position.z.ToString() + "\t" + transform.eulerAngles.y.ToString();
        //Debug.Log(outResponse);
        coordinates.WriteLine(outResponse);
        coordinates.Flush();
    }

    void SaveDispValues(float Dval)
    {
        string outResponse = id + "\t" + session + "\t" + run + "\t" + System.DateTime.Now + "\t" + Dval;
        dvals.WriteLine(outResponse);
        dvals.Flush();
    }

    void SaveTimeStamps()
    {
        string outResponse = initial_timestamp.ToString() + "\t" + trial1begin_secs.ToString() + "\t\t" + fixation_end_secs.ToString() + "\t\t" + trialbegin_secs.ToString() + "\t\t" + probe_end_secs.ToString() + "\t\t" + probe_timestamp.ToString();
        ts.WriteLine(outResponse);
        ts.Flush();
    }
 
 public static List<T> Shuffle<T>(List<T> list)  
   {  
        int n = list.Count;  
        while (n > 0) {  
            n--;  
            int k = UnityEngine.Random.Range(n, list.Count);  
            T value = list[k];  
            list[k] = list[n];  
            list[n] = value;  
        }  
        return list;
    }
}
