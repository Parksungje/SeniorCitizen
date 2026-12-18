public class Prisoner3Input : Prisoner
{
    protected override int TotalCount => 3;
    protected override string NextScene => SceneNames.Stage(4);
}
