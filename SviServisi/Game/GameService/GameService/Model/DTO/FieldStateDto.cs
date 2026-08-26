namespace GameService.Model.Dto;

public record FieldStateDto(int FieldId, int? OwnerId, bool IsMortgaged, int HouseCount);