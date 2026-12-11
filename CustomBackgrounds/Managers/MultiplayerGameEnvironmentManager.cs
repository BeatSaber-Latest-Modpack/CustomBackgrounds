using CustomBackgrounds.Settings;

namespace CustomBackgrounds.Managers;

public class MultiplayerGameEnvironmentManager : IInitializable
{
    private readonly PluginConfig pluginConfig;

    private GameObject?[] multiplayerEnvironment = Array.Empty<GameObject>();
    private GameObject?[] multiplayerPlatform = Array.Empty<GameObject>();
    private GameObject?[] multiplayerLighting = Array.Empty<GameObject>();

    private readonly GameObjectContext playerContext;

    internal MultiplayerGameEnvironmentManager(PluginConfig pluginConfig, GameObjectContext playerContext)
    {
        this.pluginConfig = pluginConfig;
        this.playerContext = playerContext;
    }

    public void Initialize()
    {
        // This manager is installed into the local active player's GameObjectContext, so its root is the
        // MultiplayerLocalActivePlayerController / MultiplayerDuelLocalActivePlayerController instance.
        // GameObject.Find can't be used here: it skips inactive objects and the player isn't active yet during Initialize.
        Transform activePlayerController = this.playerContext.transform;

        this.multiplayerEnvironment = new[]
        {
            FindChild(activePlayerController, "IsActiveObjects/Construction/ConstructionL"),
            FindChild(activePlayerController, "IsActiveObjects/Construction/ConstructionR"),
            FindChild(activePlayerController, "IsActiveObjects/Lasers"),
            FindChild(activePlayerController, "IsActiveObjects/BigSmokePS"),
            FindChild(activePlayerController, "IsActiveObjects/DustPS"),
        };

        this.multiplayerPlatform = new[]
        {
            FindChild(activePlayerController, "IsActiveObjects/Construction/PlayersPlace"),
            FindChild(activePlayerController, "IsActiveObjects/PlatformEnd"),
        };

        this.multiplayerLighting = new[]
        {
            FindChild(activePlayerController, "IsActiveObjects/DirectionalLights"),
        };

        this.HideGameEnvironment(this.pluginConfig.HideGameEnvironment);
        this.HidePlatform(this.pluginConfig.HidePlatform);
        this.HideGameLighting(this.pluginConfig.HideGameLighting);
    }

    private static GameObject? FindChild(Transform root, string path)
    {
        Transform? child = root.Find(path);

        if (child == null)
        {
            Logger.Log.Warn($"Could not find '{path}' under '{root.name}'");

            return null;
        }

        return child.gameObject;
    }

    public void HideGameEnvironment(bool shouldHide)
    {
        foreach (GameObject? gameObject in this.multiplayerEnvironment)
        {
            gameObject?.SetActive(!shouldHide);
        }
    }

    public void HidePlatform(bool shouldHide)
    {
        foreach (GameObject? gameObject in this.multiplayerPlatform)
        {
            gameObject?.SetActive(!shouldHide);
        }
    }

    public void HideGameLighting(bool shouldHide)
    {
        foreach (GameObject? gameObject in this.multiplayerLighting)
        {
            gameObject?.SetActive(!shouldHide);
        }
    }
}