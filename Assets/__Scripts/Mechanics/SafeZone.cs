using UnityEngine;

public class SafeZone : MonoBehaviour
{
    public const string TAG = "SafeZone";

    [SerializeField] LevelController levelController;

    void Awake()
    {
        if (levelController != null)
            return;

        foreach (var root in gameObject.scene.GetRootGameObjects())
        {
            foreach (var controller in root.GetComponentsInChildren<LevelController>())
            {
                if (!controller.enabled || !controller.gameObject.activeInHierarchy)
                    continue;

                if (levelController != null)
                {
                    Debug.LogError("Multiple LevelControllers in this scene. Assign one to SafeZone.", this);
                    levelController = null;
                    return;
                }

                levelController = controller;
            }
        }

        if (levelController == null)
            Debug.LogError("SafeZone needs an active LevelController in this scene.", this);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isActiveAndEnabled || !collision.CompareTag(Player.PLAYERTAG))
            return;

        if (levelController == null || !levelController.isActiveAndEnabled)
            return;

        levelController.StartLevel();
        Destroy(gameObject);
    }
}
