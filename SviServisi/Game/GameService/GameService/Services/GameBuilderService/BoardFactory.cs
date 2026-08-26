namespace GameService.Services.GameBuilderService;

using GameService.Model;
using GameService.Model.Fields;

public static class BoardFactory
{
    public static Board CreateStandard()
    {
        var fields = BoardFieldsData.Build();
        var jailPosition = fields.FindIndex(f => f is JailField);

        return new Board
        {
            Fields = fields,
            JailPosition = jailPosition
        };
    }
}