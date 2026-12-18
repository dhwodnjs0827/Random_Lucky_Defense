using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager>
{
    protected override bool isInitialized { get; set; }
    
    private readonly List<Func<UniTask>> tasks = new();

    private async void Start()
    {
        try
        {
            await InitializeAsync();
            EventManager.Dispatch(GameEventType.GameInitializeCompleted);
        }
        catch (Exception e)
        {
            CDebug.LogError($"[GameManager] {e.Message}");
            Application.Quit();
        }
    }

    public override async UniTask InitializeAsync()
    {
        if (isInitialized)
        {
            return;
        }

        await InitializeManagerAsync();
        
        isInitialized = true;
    }
    
    /// <summary>
    /// 초기 필수 Manager 초기화
    /// </summary>
    private async UniTask InitializeManagerAsync()
    {
        try
        {
#if FIREBASE_ENABLED
            tasks.Add(async () => await FirebaseManager.Instance.InitializeFirebaseAsync());
            tasks.Add(async () => await FirebaseManager.Instance.AutoSignInAsync());
#endif
            tasks.Add(LocalizationManager.Instance.InitializeAsync);
            tasks.Add(AddressableManager.Instance.InitializeAsync);
            tasks.Add(AudioManager.Instance.InitializeAsync);
            tasks.Add(DataManager.Instance.InitializeAsync);
            tasks.Add(async () =>
            {
                // 로그인 태스크 실행 이후 시점에 판단해야 하므로 태스크 내부에서 검사
                if (FirebaseManager.Instance.IsSignedIn)
                {
                    await InitializePlayerDataAsync();
                }
            });
            tasks.Add(UIManager.Instance.InitializeAsync);
            tasks.Add(SceneLoadManager.Instance.InitializeAsync);
            tasks.Add(ToastManager.Instance.InitializeAsync);

            for (int i = 0; i < tasks.Count; i++)
            {
                await tasks[i]();
                EventManager.Dispatch(GameEventType.GameInitializeProgress, (i + 1) / (float)tasks.Count);
            }
        }
        catch (Exception e)
        {
            CDebug.LogException(e);
            throw;
        }
    }

    /// <summary>
    /// 플레이어 데이터 초기화 (로그인 완료 후 호출)
    /// </summary>
    public async UniTask InitializePlayerDataAsync()
    {
        await SaveLoadManager.Instance.InitializeAsync();
        await PlayerDataManager.Instance.InitializeAsync();
    }
}
