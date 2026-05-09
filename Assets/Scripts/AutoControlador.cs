using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;

/*public class AutoControlador : MonoBehaviour
{
	[SerializeField]
	private Rigidbody rb;
	[SerializeField]
	private float potencia;
	[SerializeField]
	private float potenciaFrenos;
	[SerializeField]
	private WheelCollider ruedaDD;
	[SerializeField]
	private WheelCollider ruedaDI;
	[SerializeField]
	private WheelCollider ruedaTD;
	[SerializeField]
	private WheelCollider ruedaTI;
	[SerializeField]
	private Transform objRuedaDD;
	[SerializeField]
	private Transform objRuedaDI;
	[SerializeField]
	private Transform objRuedaTD;
	[SerializeField]
	private Transform objRuedaTI;
	[SerializeField]
	private Transform movimientoCamAfuera;
	
	private float acelerador;
	private float freno;
	private float direccion;
	private float ultVel;
	private float inerciaLatAfuera;
	private float inerciaLongAfuera;
	

    void Update()
    {
		Inputs();
		
		Direccion();
        Motor();
		Frenos();
		Ruedas();
		Camaras();
    }
	
	void Inputs()
	{
		if(Input.GetKey(KeyCode.UpArrow))
		{
			acelerador = Mathf.Clamp01(acelerador + 5f * Time.deltaTime);
		}
		else
		{
			acelerador = Mathf.Clamp01(acelerador - 10f * Time.deltaTime);
		}
		
		if(Input.GetKey(KeyCode.DownArrow))
		{
			freno = Mathf.Clamp01(freno + 5f * Time.deltaTime);
		}
		else
		{
			freno = Mathf.Clamp01(freno - 10f * Time.deltaTime);
		}
		
		if(Input.GetKey(KeyCode.LeftArrow))
		{
			direccion = Mathf.Lerp(direccion, -1f, 1f * Time.deltaTime);
		}
		else if(Input.GetKey(KeyCode.RightArrow))
		{
			direccion = Mathf.Lerp(direccion, 1f, 1f * Time.deltaTime);
		}
		else
		{
			direccion = Mathf.Lerp(direccion, 0f, 3f * Time.deltaTime);
		}
	}
	
	void Direccion()
	{
		ruedaDD.steerAngle = 20f * Mathf.Clamp(direccion, -1f, 1f);
		ruedaDI.steerAngle = 20f * Mathf.Clamp(direccion, -1f, 1f);
	}
	
	void Motor()
	{
		ruedaDD.motorTorque = 0f;
		ruedaDI.motorTorque = 0f;
		ruedaTD.motorTorque = Mathf.Clamp01(acelerador) * potencia;
		ruedaTI.motorTorque = Mathf.Clamp01(acelerador) * potencia;
	}
	
	void Frenos()
	{
		ruedaDD.brakeTorque = Mathf.Clamp01(freno) * 0.65f * potenciaFrenos;
		ruedaDI.brakeTorque = Mathf.Clamp01(freno) * 0.65f * potenciaFrenos;
		ruedaTD.brakeTorque = Mathf.Clamp01(freno) * 0.35f * potenciaFrenos;
		ruedaTI.brakeTorque = Mathf.Clamp01(freno) * 0.35f * potenciaFrenos;
	}
	
	void Ruedas()
	{
		CoincidirRuedas(ruedaDD, objRuedaDD);
		CoincidirRuedas(ruedaDI, objRuedaDI);
		CoincidirRuedas(ruedaTD, objRuedaTD);
		CoincidirRuedas(ruedaTI, objRuedaTI);
	}
	
	void CoincidirRuedas(WheelCollider wheelCo, Transform wheelObj)
	{
		Vector3 wheelPosicion = new Vector3();
		Quaternion wheelRotacion = new Quaternion();
		
		wheelCo.GetWorldPose(out wheelPosicion, out wheelRotacion);
		wheelObj.position = wheelPosicion;
		wheelObj.rotation = wheelRotacion;
	}
	
	void Camaras()
	{
		float divisionAcel = (rb.velocity.magnitude * 3.6f) - ultVel;
		ultVel = rb.velocity.magnitude * 3.6f;
			
		// CAM AFUERA		
		float calculoLongAfuera = Mathf.Lerp(inerciaLongAfuera, divisionAcel * 10f, 1f * Time.deltaTime);
		inerciaLongAfuera = Mathf.Clamp(calculoLongAfuera, -2f, 2f);
		float calculoLatAfuera = Mathf.Lerp(inerciaLatAfuera, rb.angularVelocity.y, 2.5f * Time.deltaTime);
		inerciaLatAfuera = Mathf.Clamp(calculoLatAfuera, -0.5f, 0.5f);
		
		movimientoCamAfuera.localEulerAngles = new Vector3(inerciaLongAfuera * -0.4f, inerciaLatAfuera * -20f, inerciaLatAfuera * -3f);
	}
}*/

public class AutoControlador : NetworkBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float potencia;
    [SerializeField] private float potenciaFrenos;

    [SerializeField] private WheelCollider ruedaDD, ruedaDI, ruedaTD, ruedaTI;
    [SerializeField] private Transform objRuedaDD, objRuedaDI, objRuedaTD, objRuedaTI;
    [SerializeField] private Transform movimientoCamAfuera;

    // El suavizado del input sigue igual, pero como variables locales
    private float acelerador;
    private float freno;
    private float direccion;
    private float ultVel;
    private float inerciaLatAfuera;
    private float inerciaLongAfuera;

    // ─── Fusion: reemplaza FixedUpdate ────────────────────────────
    public override void FixedUpdateNetwork()
    {
        // Solo procesa si hay input disponible para este objeto
        if (!GetInput(out NetworkInputData input)) return;

        // Tu lógica de suavizado original, ahora basada en el input de red
        ProcesarInput(input);
        Direccion();
        Motor();
        Frenos();
        Ruedas();
    }

    // ─── Solo cámara en Update, y solo para el jugador local ──────
    void Update()
    {
        if (HasInputAuthority)
        {
            Camaras();
        }
    }

    // ─── Tu suavizado original intacto, ahora recibe el input ─────
    void ProcesarInput(NetworkInputData input)
    {
        float dt = Runner.DeltaTime; // DeltaTime de red, no de Unity

        acelerador = input.Acelerando
            ? Mathf.Clamp01(acelerador + 5f * dt)
            : Mathf.Clamp01(acelerador - 10f * dt);

        freno = input.Frenando
            ? Mathf.Clamp01(freno + 5f * dt)
            : Mathf.Clamp01(freno - 10f * dt);

        if (input.Izquierda)
            direccion = Mathf.Lerp(direccion, -1f, 1f * dt);
        else if (input.Derecha)
            direccion = Mathf.Lerp(direccion, 1f, 1f * dt);
        else
            direccion = Mathf.Lerp(direccion, 0f, 3f * dt);
    }

    // ─── Tus métodos originales sin cambios ───────────────────────
    void Direccion()
    {
        ruedaDD.steerAngle = 20f * Mathf.Clamp(direccion, -1f, 1f);
        ruedaDI.steerAngle = 20f * Mathf.Clamp(direccion, -1f, 1f);
    }

    void Motor()
    {
        ruedaDD.motorTorque = 0f;
        ruedaDI.motorTorque = 0f;
        ruedaTD.motorTorque = Mathf.Clamp01(acelerador) * potencia;
        ruedaTI.motorTorque = Mathf.Clamp01(acelerador) * potencia;
    }

    void Frenos()
    {
        ruedaDD.brakeTorque = Mathf.Clamp01(freno) * 0.65f * potenciaFrenos;
        ruedaDI.brakeTorque = Mathf.Clamp01(freno) * 0.65f * potenciaFrenos;
        ruedaTD.brakeTorque = Mathf.Clamp01(freno) * 0.35f * potenciaFrenos;
        ruedaTI.brakeTorque = Mathf.Clamp01(freno) * 0.35f * potenciaFrenos;
    }

    void Ruedas()
    {
        CoincidirRuedas(ruedaDD, objRuedaDD);
        CoincidirRuedas(ruedaDI, objRuedaDI);
        CoincidirRuedas(ruedaTD, objRuedaTD);
        CoincidirRuedas(ruedaTI, objRuedaTI);
    }

    void CoincidirRuedas(WheelCollider wheelCo, Transform wheelObj)
    {
        wheelCo.GetWorldPose(out Vector3 pos, out Quaternion rot);
        wheelObj.SetPositionAndRotation(pos, rot);
    }

    void Camaras()
    {
        float divisionAcel = (rb.velocity.magnitude * 3.6f) - ultVel;
        ultVel = rb.velocity.magnitude * 3.6f;

        float calculoLong = Mathf.Lerp(inerciaLongAfuera, divisionAcel * 10f, 1f * Time.deltaTime);
        inerciaLongAfuera = Mathf.Clamp(calculoLong, -2f, 2f);

        float calculoLat = Mathf.Lerp(inerciaLatAfuera, rb.angularVelocity.y, 2.5f * Time.deltaTime);
        inerciaLatAfuera = Mathf.Clamp(calculoLat, -0.5f, 0.5f);

        movimientoCamAfuera.localEulerAngles = new Vector3(
            inerciaLongAfuera * -0.4f,
            inerciaLatAfuera * -20f,
            inerciaLatAfuera * -3f
        );
    }
}
