using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
public class LevelController : MonoBehaviour
{
    [SerializeField] UnityEvent onLevelStarted = new UnityEvent();
    [SerializeField] bool startLevelOnPlay;

	public bool IsStarted { get; private set; }

	readonly List<ILevelStartHandler> handlers = new();

    void Awake()
    {
        CollectHandlers();
    }

    void Start()
    {
        if (startLevelOnPlay) {
            StartLevel();
        }
	}

    void CollectHandlers()
    {
        handlers.Clear();
        var scene = gameObject.scene;
        if (!scene.IsValid())
            return;

        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var handler in root.GetComponentsInChildren<ILevelStartHandler>())
            {
                if (handler is MonoBehaviour component && component.enabled && component.gameObject.activeInHierarchy)
                    handlers.Add(handler);
            }
        }
    }

    public void StartLevel()
    {
        if (IsStarted || !isActiveAndEnabled)
            return;

        IsStarted = true;
        foreach (var handler in handlers)
        {
            var component = (MonoBehaviour)handler;
            if (component == null || !component.isActiveAndEnabled || component.gameObject.scene != gameObject.scene)
                continue;

            try
            {
                handler.OnLevelStarted();
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception, component);
            }
        }

        onLevelStarted.Invoke();
    }

#if UNITY_EDITOR
    public IReadOnlyList<ILevelStartHandler> GetDetectedHandlers()
    {
        if (!Application.IsPlaying(gameObject))
            CollectHandlers();

        return handlers;
    }
#endif
}
