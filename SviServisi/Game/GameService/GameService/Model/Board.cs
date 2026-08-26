namespace GameService.Model;

using GameService.Model.Enums;
using GameService.Model.Fields;

public class Board
{
    public required IReadOnlyList<Field> Fields { get; init; }
    public int JailPosition { get; init; }

    public int Count => Fields.Count;

    public Field GetFieldAt(int position) => Fields[position];

    public int IndexOf(Field field) => IndexOfId(field.Id);

    public int IndexOfId(int fieldId)
    {
        if(Fields[fieldId].Id == fieldId)
            return fieldId;
        for (int i = 0; i < Fields.Count; i++)
            if (Fields[i].Id == fieldId) 
                return i;
        throw new InvalidOperationException($"Field {fieldId} not found on board");
    }

    public bool OwnsAllInGroup(int playerId, CityGroup group) =>
        Fields.OfType<CityField>()
              .Where(f => f.Group == group)
              .All(f => f.OwnerId == playerId);

    public int CountOwnedInCategory(int playerId, FieldCategory category) =>
        Fields.OfType<PropertyField>()
              .Count(f => f.OwnerId == playerId && GetCategory(f) == category);

    private static FieldCategory GetCategory(PropertyField f) => f switch
    {
        NationalParkField => FieldCategory.NationalPark,
        UtilityField => FieldCategory.Utility,
        CityField => FieldCategory.City,
        _ => throw new InvalidOperationException()
    };

    public int FindNearestPosition<TField>(int fromPosition) where TField : Field
    {
        for (int offset = 1; offset <= Fields.Count; offset++)
        {
            var idx = (fromPosition + offset) % Fields.Count;
            if (Fields[idx] is TField) return idx;
        }
        throw new InvalidOperationException($"No field of type {typeof(TField).Name} on board");
    }

    public IEnumerable<CityField> GetGroupFields(CityGroup group) =>
        Fields.OfType<CityField>().Where(f => f.Group == group);
}