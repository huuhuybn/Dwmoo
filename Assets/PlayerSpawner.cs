using Fusion;
using UnityEngine;

public class PlayerSpawner : SimulationBehaviour,IPlayerJoined
{
    public NetworkObject PlayerPref;
    public void PlayerJoined(PlayerRef player)
    {
        if (player != Runner.LocalPlayer)
        {
            return;
        }
        Runner.Spawn(PlayerPref, new Vector3(0,0,0), Quaternion.identity);
    }
}
