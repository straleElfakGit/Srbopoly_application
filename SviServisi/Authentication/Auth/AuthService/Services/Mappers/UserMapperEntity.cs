using AuthService.Model;
using AuthService.Model.DTO;

namespace AuthService.Mappers;

public static class UserMapperDE
{
    public static UserDto ToDto(UserEntity entity)
    {
        return new UserDto
        {
            Id = entity.ID,
            Username = entity.Username,
            Points = entity.Points
        };
    }

    public static UserEntity ToEntity(UserDto dto)
    {
        return new UserEntity
        {
            ID = dto.Id,
            Username = dto.Username,
            Points = dto.Points
        };
    }
}