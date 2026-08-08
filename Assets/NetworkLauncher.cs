using Fusion;
using UnityEngine;

public class NetworkLauncher : MonoBehaviour
{
    private NetworkRunner runner;
    async void Start()
    {
        runner = GetComponent<NetworkRunner>(); 
        var result = await runner.StartGame(new StartGameArgs
        {
            GameMode = GameMode.Shared, 
            SessionName =  "ONLINE_DEMO_2026"
        });
        if (result.Ok)
        { Debug.Log("Ket noi thanh cong");
        }
        else
        { Debug.Log("Ket noi ko thanh cong");
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
