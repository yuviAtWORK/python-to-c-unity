using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using Unity.VisualScripting;
public class scroltEXT : MonoBehaviour
{
   [SerializeField] private float scrollX;
    public float speed,scrollFactor;
   [SerializeField] private Canvas canvas;
 
    private Text text;
    private void Awake()
    {
        text = GetComponent<Text>();
    }
    private void Start()
    {
      
    }
    private void FixedUpdate()
    {
        scrollX = Input.GetAxis("Mouse ScrollWheel");
        transform.position += new Vector3(0,scrollX  * speed, 0);
        //text.rectTransform.localPosition += new Vector3(0,scrollX * 100 * scrollFactor);
        //Inorder to scroll, we need to increase rect size and increase transform size.
        //mask the outer stuff with black/ ui elements.
        
    }

}
