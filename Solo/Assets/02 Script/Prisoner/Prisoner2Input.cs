public class Prisoner2Input : Prisoner
{
    protected override int TotalCount => 2;
    protected override string NextScene => SceneNames.Stage(3);
}
