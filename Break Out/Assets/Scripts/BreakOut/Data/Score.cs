using System.Collections.Generic;
using EasyH.Tool.DBKit;

public class Score : IDictionaryable<Score>
{

    public string userId;
    public int score;
    public string displayName;

    public Score()
    {
        userId = "";
        score = 0;
    }

    public Score(string userId, int score, string displayName = null)
    {
        this.userId = userId;
        this.score = score;
        this.displayName = displayName ?? userId;
    }

    public IDictionary<string, object> ToDictionary()
    {
        IDictionary<string, object> newScoreMap = new Dictionary<string, object>();

        newScoreMap["userId"] = userId;
        newScoreMap["score"] = score;
        newScoreMap["displayName"] = displayName ?? userId;

        return newScoreMap;
    }

    public bool SetValueFromDictionary(
        IDictionary<string, object> value)
    {
        if (!value.ContainsKey("userId") ||
            !value.ContainsKey("score"))
            return false;

        userId = value["userId"].ToString();
        if (value["score"] == null || !int.TryParse(value["score"].ToString(), out score)) return false;
        displayName = value.TryGetValue("displayName", out object name) ? name?.ToString() ?? userId : userId;

        return true;
    }

    public override string ToString()
    {
        return string.Format("{0} : {1}", userId, score);
    }

}