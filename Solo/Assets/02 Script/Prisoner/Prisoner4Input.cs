public class Prisoner4Input : Prisoner
{
    protected override int TotalCount => 4;
    protected override string NextScene => SceneNames.Stage(5);
}
