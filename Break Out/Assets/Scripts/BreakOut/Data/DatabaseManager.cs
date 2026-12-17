using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using EasyH.Unity;
using UnityEngine;
using UnityEngine.Networking;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#else
using Firebase.Auth;
#endif

public class DatabaseManager : MonoSingleton<DatabaseManager>
{
    private const string Endpoint = "https://us-central1-superpongbros.cloudfunctions.net/ranking";
    private const string QueueKey = "Ranking.PendingRuns";

    [Serializable]
    public class Row { public string displayName; public int score; }

    [Serializable]
    public class Award { public int index, rank; public bool champion; }

    [Serializable]
    public class Reply
    {
        public string runId, state, error;
        public int current, index, credits;
        public long serverTime, endsAt;
        public Row[] scores;
        public Award[] awards;
    }

    [Serializable]
    private class Request
    {
        public string action, selection, runId, displayName;
        public int score;
    }

    [Serializable]
    private class PendingRuns { public List<Request> items = new List<Request>(); }

    private PendingRuns _pending;
    private Task<string> _authentication;
    private bool _sending;
    public string SubmissionStatus { get; private set; }
    public bool HasPending => _pending.items.Count > 0;

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void FirebaseRankingToken(string receiver);

    private TaskCompletionSource<string> _webToken;
    public void OnRankingToken(string token) => _webToken?.TrySetResult(token);

    private IEnumerator ExpireToken(TaskCompletionSource<string> token)
    {
        yield return new WaitForSecondsRealtime(10);
        token.TrySetException(new TimeoutException("Ranking sign-in timed out"));
    }
#endif

    private void Start()
    {
        if (Application.isPlaying) _ = Flush();
    }

    protected override void OnCreate()
    {
        _pending = JsonUtility.FromJson<PendingRuns>(PlayerPrefs.GetString(QueueKey, "{}")) ?? new PendingRuns();
        if (_pending.items == null) _pending.items = new List<Request>();
    }

    public async Task<string> StartRun()
    {
        return (await Send(new Request { action = "start" })).runId;
    }

    public Task<Reply> Board(string selection) => Send(new Request { action = "board", selection = selection });
    public Task<Reply> Profile() => Send(new Request { action = "profile" });

    public void Submit(string runId, int score)
    {
        _pending.items.Add(new Request
        {
            action = "submit",
            runId = runId,
            score = Mathf.Max(0, score),
            displayName = PlayerManager.Instance.PlayerName
        });
        SaveQueue();
        _ = Flush();
    }

    public async Task Flush()
    {
        if (_sending || !HasPending) return;
        _sending = true;
        SubmissionStatus = "Submitting ranked result...";
        bool rejected = false;
        try
        {
            while (HasPending)
            {
                using var response = await Post(_pending.items[0]);
                if (response.responseCode != 400 && response.responseCode != 403 && response.responseCode != 410)
                    Read(response);
                else
                    rejected = true;
                _pending.items.RemoveAt(0);
                SaveQueue();
            }
            SubmissionStatus = rejected ? "A ranked result was rejected" : "Ranked result submitted";
        }
        catch (Exception)
        {
            SubmissionStatus = "Submission pending. Select Retry to resend.";
        }
        finally
        {
            _sending = false;
        }
    }

    private void SaveQueue()
    {
        PlayerPrefs.SetString(QueueKey, JsonUtility.ToJson(_pending));
        PlayerPrefs.Save();
    }

    private async Task<Reply> Send(Request request)
    {
        using var response = await Post(request);
        return Read(response);
    }

    private static Reply Read(UnityWebRequest response)
    {
        if (response.result != UnityWebRequest.Result.Success)
            throw new InvalidOperationException(response.error);
        return JsonUtility.FromJson<Reply>(response.downloadHandler.text);
    }

    private async Task<UnityWebRequest> Post(Request request)
    {
        string token = null;
        if (request.action != "board")
        {
            var authentication = _authentication ??= GetToken();
            try { token = await authentication; }
            finally
            {
                if (_authentication == authentication) _authentication = null;
            }
        }

        var response = new UnityWebRequest(Endpoint, "POST");
        response.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(JsonUtility.ToJson(request)));
        response.downloadHandler = new DownloadHandlerBuffer();
        response.SetRequestHeader("Content-Type", "application/json");
        if (token != null) response.SetRequestHeader("Authorization", "Bearer " + token);
        response.timeout = 10;
        try
        {
            var operation = response.SendWebRequest();
            if (!operation.isDone)
            {
                var completed = new TaskCompletionSource<bool>();
                operation.completed += _ => completed.TrySetResult(true);
                await completed.Task;
            }
            return response;
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }

    private async Task<string> GetToken()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        _webToken = new TaskCompletionSource<string>();
        var token = _webToken.Task;
        StartCoroutine(ExpireToken(_webToken));
        FirebaseRankingToken(gameObject.name);
#else
        var token = GetNativeToken();
        if (await Task.WhenAny(token, Task.Delay(10000)) != token)
            throw new TimeoutException("Ranking sign-in timed out");
#endif
        string value = await token;
        if (string.IsNullOrEmpty(value)) throw new InvalidOperationException("Ranking sign-in failed");
        return value;
    }

#if !UNITY_WEBGL || UNITY_EDITOR
    private static async Task<string> GetNativeToken()
    {
        var auth = FirebaseAuth.DefaultInstance;
        var user = auth.CurrentUser ?? (await auth.SignInAnonymouslyAsync()).User;
        return await user.TokenAsync(false);
    }
#endif
}
