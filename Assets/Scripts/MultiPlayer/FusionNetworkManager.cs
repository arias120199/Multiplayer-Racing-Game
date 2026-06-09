using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Addons.Physics;
using Fusion.Sockets;
using UnityEngine;
using UnityEngine.SceneManagement;


public class FusionNetworkManager : MonoBehaviour, INetworkRunnerCallbacks
{
    [Header("Prefab y Spawns")]
    [SerializeField] private NetworkPrefabRef _carPrefab;
    [SerializeField] private Transform[] _spawnPoints;

    private NetworkRunner _runner;
    private Dictionary<PlayerRef, NetworkObject> _carros = new();

    // ── Botones UI ────────────────────────────────────────────────
    public async void CrearPartida()
    {
        _runner = CrearRunner();

        // ✅ El Host sí especifica la escena y el SceneManager
        var sceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>();

        var result = await _runner.StartGame(new StartGameArgs
        {
            GameMode = GameMode.Host,
            SessionName = "Carrera01",
            PlayerCount = 2,
            Scene = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex),
            SceneManager = sceneManager
        });

        if (result.Ok)
            GameObject.Find("CameraUI")?.SetActive(false);
        else
            Debug.LogError($"Error al crear partida: {result.ShutdownReason}");
    }

    public async void UnirsePartida()
    {
        _runner = CrearRunner();

        // ✅ El Cliente NO especifica Scene ni SceneManager propio
        //    La escena ya está cargada en ParrelSync, el host la gestiona
        var result = await _runner.StartGame(new StartGameArgs
        {
            GameMode = GameMode.Client,
            SessionName = "Carrera01",
            //DisableClientSessionCreation = true   // ← evita que el cliente cree sala nueva
        });

        if (result.Ok)
            GameObject.Find("CameraUI")?.SetActive(false);
        else
            Debug.LogError($"Error al unirse: {result.ShutdownReason}");
    }

    private NetworkRunner CrearRunner()
    {
        // ✅ Evita crear duplicados si ya existe un runner
        if (_runner != null) return _runner;

        var go = new GameObject("NetworkRunner");
        var runner = go.AddComponent<NetworkRunner>();

       var Physics = go.AddComponent<RunnerSimulatePhysics3D>();
        Physics.ClientPhysicsSimulation = ClientPhysicsSimulation.SimulateForward;

        runner.ProvideInput = true;
        runner.AddCallbacks(this);
        return runner;
    }

    // ── Callbacks ─────────────────────────────────────────────────
    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if (!runner.IsServer) return;

        int index = _carros.Count % _spawnPoints.Length;
        var carro = runner.Spawn(
            _carPrefab,
            _spawnPoints[index].position,
            _spawnPoints[index].rotation,
            player
        );
        _carros[player] = carro;
    }

    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        if (_carros.TryGetValue(player, out var carro))
        {
            runner.Despawn(carro);
            _carros.Remove(player);
        }
    }

    public void OnInput(NetworkRunner runner, NetworkInput input)
    {
        input.Set(new NetworkInputData
        {
            Acelerando = Input.GetKey(KeyCode.UpArrow),
            Frenando = Input.GetKey(KeyCode.DownArrow),
            Izquierda = Input.GetKey(KeyCode.LeftArrow),
            Derecha = Input.GetKey(KeyCode.RightArrow)
        });
    }

    // ── Callbacks vacíos requeridos ───────────────────────────────
    public void OnConnectedToServer(NetworkRunner r) { }
    public void OnDisconnectedFromServer(NetworkRunner r, NetDisconnectReason reason) { }
    public void OnConnectFailed(NetworkRunner r, NetAddress a, NetConnectFailedReason reason) { }
    public void OnConnectRequest(NetworkRunner r, NetworkRunnerCallbackArgs.ConnectRequest req, byte[] token) { }
    public void OnCustomAuthenticationResponse(NetworkRunner r, Dictionary<string, object> d) { }
    public void OnHostMigration(NetworkRunner r, HostMigrationToken t) { }
    public void OnObjectEnterAOI(NetworkRunner r, NetworkObject o, PlayerRef p) { }
    public void OnObjectExitAOI(NetworkRunner r, NetworkObject o, PlayerRef p) { }
    public void OnReliableDataProgress(NetworkRunner r, PlayerRef p, ReliableKey k, float f) { }
    public void OnReliableDataReceived(NetworkRunner r, PlayerRef p, ReliableKey k, ArraySegment<byte> d) { }
    public void OnSceneLoadDone(NetworkRunner r) { }
    public void OnSceneLoadStart(NetworkRunner r) { }
    public void OnSessionListUpdated(NetworkRunner r, List<SessionInfo> l) { }
    public void OnShutdown(NetworkRunner r, ShutdownReason reason) { }
    public void OnUserSimulationMessage(NetworkRunner r, SimulationMessage m) { }  // ✅ solo uno
    public void OnInputMissing(NetworkRunner r, PlayerRef p, NetworkInput i) { }  // ✅ vacío, no throw

    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
    {
        throw new NotImplementedException();
    }
}
