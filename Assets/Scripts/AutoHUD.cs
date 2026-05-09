using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AutoHUD : MonoBehaviour
{
	[SerializeField]
	private Rigidbody rb;
	[SerializeField]
	private TMP_Text txtVelocidad;
	
	private float velocidad;

    void Update()
    {
        SyncDatos();
		
		SyncHUD();
    }
	
	void SyncDatos()
	{
		velocidad = rb.velocity.magnitude * 3.6f;
	}
	
	void SyncHUD()
	{
		txtVelocidad.text = "" + Mathf.RoundToInt(velocidad);
	}
}
