using SavePoint.Application.DTOs;
using SavePoint.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavePoint.Application.Interface;
public interface IUserGameService
{
    Task<List<UserGameResponseDto>> GetAllAsync(int userId);
    Task<UserGameResponseDto> CreateAsync(int userId, CreateUserGameDto dto);
    Task<UserGameResponseDto> UpdateAsync(int id, int userId, UpdateUserGameDto dto);
    Task DeleteAsync(int id, int userId);
}
