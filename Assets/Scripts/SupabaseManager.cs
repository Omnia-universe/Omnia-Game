
using System.Threading.Tasks;
using Supabase;
using UnityEngine;

public class SupabaseManager : MonoBehaviour
{
    public static SupabaseManager Instance { get; private set; }

    public Client Supabase { get; private set; }

    public Task InitializationTask { get; private set; }

    private const string Url =
        "https://fvddrdggjytsnojjzwlg.supabase.co";

    private const string Key =
        "sb_publishable_a-x1ZHyf-1-5Hm2JhlMhdQ_sPZngPgb";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializationTask = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        Supabase = new Client(
            Url,
            Key,
            new SupabaseOptions
            {
                AutoConnectRealtime = true
            }
        );

        await Supabase.InitializeAsync();

        Debug.Log("OMNIA connected to Supabase!");
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
