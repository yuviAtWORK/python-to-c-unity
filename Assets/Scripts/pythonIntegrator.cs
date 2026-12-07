using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using System.Threading.Tasks;
public class pythonIntegrator :  MonoBehaviour //main python runner script.
{
    //I need to make sure that the models stays inside the gpu vram and continues to stay in it.
    string PyScriptLoc = "C:/Users/yuvra/pyTOc/Assets/Scripts/PythonScript.py"; //placeholder location.
    string inputData = "What is your name?";
    public InputField inputfieldname;
    public Text pythonOutput;
    public string outputData;
    public bool developerMode = false;
     public async Task pyThonRunner(string ScriptLocation, string inputData) //getting a task async and completeting it.
     {
        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = "python",
            Arguments = ScriptLocation,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        psi.EnvironmentVariables["PYTHONIOENCODING"] = "utf-8"; //changing encoding.
        using (Process process = new Process { StartInfo = psi }) //creating a new process.
        {   process.Start();
            using (StreamWriter sw = process.StandardInput) //writing to python.
            {
                sw.WriteLine(inputData);
            }
            pythonOutput.text = "";
            while (!process.HasExited) //trying to get the same instance back in.
            {
                inputfieldname.interactable = false;
                outputData = await process.StandardOutput.ReadLineAsync();
                pythonOutput.text = "";
                pythonOutput.text += outputData;
            }
            if (process.HasExited == true) 
            {
             inputfieldname.interactable = true;
            }
        }
     }
    private void FixedUpdate() 
    {
        if (pythonOutput.text == "" ) 
        {
            pythonOutput.text = "thinking";//add a thinking hash here.
        }
    }
    private void Awake()
    {
        if (PlayerPrefs.GetInt("FirstTime") == 0 && developerMode == false) 
        {//first time code here.
            string floatLoc = Application.dataPath + "pythonCode.txt";
            using (StreamWriter sw = File.CreateText(floatLoc))
            {//write python code here.
                sw.WriteLine("import sys");
                sw.WriteLine("import ollama");
                sw.WriteLine("input_data = sys.stdin.read().strip()");
                sw.WriteLine("stream = ollama.chat(");
                sw.WriteLine("model =\"gemma2\",");
                sw.WriteLine("messages=[{'role':'user','content':input_data}],");
                sw.WriteLine("stream = True");
                sw.WriteLine(")");
                sw.WriteLine("for chunk in stream:");
                sw.WriteLine("  print(chunk['message']['content'],flush=True)");
                sw.WriteLine("  sys.stdout.flush()");
            }
            File.Move(floatLoc, Application.dataPath + "pyp.py");
            PlayerPrefs.SetInt("FirstTime", 1);
            PlayerPrefs.Save();
        }
    }
    public async void onSubmit(string text) 
    {
        inputData = text;
        inputfieldname.Select();
        inputfieldname.text = "";
        if (text != null)
        {   
            await pyThonRunner(PyScriptLoc, inputData);
            outputData = null;
        }
    }
}
