public class Prisoner1Input : Prisoner
{
    protected override int TotalCount => 1;
    protected override string NextScene => SceneNames.Stage(2);
}
