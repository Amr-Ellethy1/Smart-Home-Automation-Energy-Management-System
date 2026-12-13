namespace SmartHomeSystem.Models.Builders;

public class SceneDirector
{
    public void BuildGoodNightScene(SceneBuilder builder)
    {
        builder.CreateNewScene("Good Night");

        builder.AddLightAction();
        builder.AddTVAction();
        builder.AddACAction();
        builder.AddDoorAction();
    }

    public void BuildAwayModeScene(SceneBuilder builder)
    {
        builder.CreateNewScene("Away Mode");

        builder.AddLightAction();
        builder.AddTVAction();
        builder.AddACAction();
        builder.AddDoorAction();
    }
}