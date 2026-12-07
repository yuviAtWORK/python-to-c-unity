using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;
using UnityEngine.UI;
using Unity.VisualScripting;
public class Scene_manager : MonoBehaviour
{
    //create a translational layer to check for function.
    private void Start()
    {
        //openObjectType("notepad");
    }

    public static void openObjectType(string name)
    {
        try {Process.Start(name);}
        catch (System.Exception){
            UnityEngine.Debug.Log("Object Not found in the system.");}   
    }

    public void exit() 
    {
        Application.Quit();
    }

}
