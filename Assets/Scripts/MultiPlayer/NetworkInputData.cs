using Fusion;

public struct NetworkInputData : INetworkInput
{
    // Enviamos los botones crudos, el suavizado lo hacemos en el carro
    public NetworkBool Acelerando;
    public NetworkBool Frenando;
    public NetworkBool Izquierda;
    public NetworkBool Derecha;
}
