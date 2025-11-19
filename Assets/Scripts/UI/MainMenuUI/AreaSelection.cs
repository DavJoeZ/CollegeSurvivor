using UnityEngine;

[CreateAssetMenu(fileName = "AreaSelection", menuName = "College Survivor/AreaSelection")]
public class AreaSelection : ScriptableObject
{
    [SerializeField] Sprite Stageicon;
    public Sprite StageIcon { get => Stageicon; private set => Stageicon = value; }

    [SerializeField] string Stagename;
    public string StageName { get => Stagename; private set => Stagename = value; }

    [SerializeField] string Stagepath;
    public string StagePath { get => Stagepath; private set => Stagepath = value; }
}
