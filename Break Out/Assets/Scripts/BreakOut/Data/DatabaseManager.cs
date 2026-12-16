using System;
using System.Collections.Generic;
using EasyH;
using EasyH.Unity;
using EasyH.Tool.DBKit;
using System.Linq;
using UnityEngine;
#if !UNITY_WEBGL || UNITY_EDITOR
using Firebase.Auth;
using Firebase.Database;
#else
using System.Runtime.InteropServices;
#endif

public class FirebaseWebGLScoreConnector :
    FirebaseWebGLConnector<string, Score> { }

public class DatabaseManager : MonoSingleton<DatabaseManager>,
    IObservable<IList<Score>>
{

    private const int ScoreLimit = 20;
    private const string Season = "Season1";

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void FirebaseSubmitBestScore(string season, string displayName, int score, string receiver);
#endif

    private readonly ISet<IObserver<IList<Score>>> _observers
        = new HashSet<IObserver<IList<Score>>>();
    private IDatabaseConnector<string, Score> _dbConnector;

    public IDictionary<string, Score> _dic;

    public IDisposable Subscribe(IObserver<IList<Score>> observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
            if (_dic != null)
            {
                observer.OnNext(GetScoreLeader());
            }
        }

        return new Unsubscriber<IList<Score>>(_observers, observer);
    }

    protected override void OnCreate()
    {
        _dic = new Dictionary<string, Score>();
        
#if !UNITY_WEBGL || UNITY_EDITOR
        _dbConnector = new FirebaseConnector<string, Score>();
#else
        _dbConnector
            = gameObject.AddComponent<FirebaseWebGLScoreConnector>();
#endif
        _dbConnector.Connect(new[] { "SeasonLeaders", Season });
        GetLeader();
    }

    public void AddScoreToLeaders(int score)
    {
        if (score <= 0) return;
        string displayName = PlayerManager.Instance.PlayerName;
#if !UNITY_WEBGL || UNITY_EDITOR
        SubmitNativeScore(score, displayName);
#else
        FirebaseSubmitBestScore(Season, displayName, score, gameObject.name);
#endif
    }

#if !UNITY_WEBGL || UNITY_EDITOR
    private async void SubmitNativeScore(int score, string displayName)
    {
        try
        {
            var auth = FirebaseAuth.DefaultInstance;
            var user = auth.CurrentUser ?? (await auth.SignInAnonymouslyAsync()).User;
            var board = FirebaseDatabase.DefaultInstance.RootReference
                .Child("SeasonLeaders").Child(Season).Child(user.UserId);
            await board.RunTransaction(current =>
            {
                var previous = current.Child("score").Value;
                int best = previous != null && int.TryParse(previous.ToString(), out int old)
                    ? Math.Max(old, score) : score;
                current.Value = new Score(user.UserId, best, displayName).ToDictionary();
                return TransactionResult.Success(current);
            }, false);
            if (this) GetLeader();
        }
        catch (Exception error)
        {
            Debug.LogWarning("Score submission failed: " + error.Message);
        }
    }
#endif

    public void OnBestScoreSubmitted()
    {
        GetLeader();
    }

    public void GetLeader()
    {
        _dbConnector.GetAllRecord(GetLeaderCallback, message => Debug.LogWarning(message));

    }

    public void GetLeaderCallback(IDictionary<string, Score> data)
    {
        _dic = data;
        Notify();
        
    }

    private IList<Score> GetScoreLeader()
    {
        if (_dic == null) return null;

        List<Score> ret = _dic.Values.ToList();
        ret.Sort((a, b) =>
        {
            return -a.score.CompareTo(b.score);
        });

        return ret.Take(ScoreLimit).ToList();
        
    }

    private void Notify()
    {
        if (_dic == null) return;

        IList<Score> ret = GetScoreLeader();
        
        foreach (IObserver<IList<Score>> target in _observers)
        {
            target.OnNext(ret);
        }
    }

}