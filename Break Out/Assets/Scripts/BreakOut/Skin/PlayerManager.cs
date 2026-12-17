using System.Collections.Generic;
using EasyH.Unity;
using EasyH;

public class PlayerManager : Singleton<PlayerManager>
{

    private IList<CharacterInfor> _infor;
    public int NowKey { get; set; }

    private const string NameKey = "player.displayName";
    private string name;
    
    public string PlayerName
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            name = value.Trim();
            if (name.Length > 20) name = name.Substring(0, 20);
            UnityEngine.PlayerPrefs.SetString(NameKey, name);
            UnityEngine.PlayerPrefs.Save();
        }
    }

    // Start is called before the first frame update
    protected override void OnCreate() {
        
        name = UnityEngine.PlayerPrefs.GetString(NameKey, "Pong");
        _infor = new List<CharacterInfor>();

        IListConnector<string> lc = new JsonListConnector<string>();

        foreach (string s in lc.ReadData("CharacterInfor")) {
            _infor.Add(ResourceManager.Instance.ResourceConnector.
                Import<CharacterInfor>(s));
        }
    }

    public IList<CharacterInfor> GetCharacterInfor() {
        return _infor;
    }
}
