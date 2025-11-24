using UnityEngine;

/// <summary>
/// Simple conteneur pour une route entre deux bâtiments.
/// </summary>
[System.Serializable]
public class S_TransporterRoute
{
    public S_Building Source;
    public S_Building Target;

    public S_TransporterRoute(S_Building s, S_Building t)
    {
        if(s!=t)
        {
            Source = s;
            Target = t;
        }
       
    }
}
