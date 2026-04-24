using SavePoint.Application.DTOs;
using SavePoint.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavePoint.Application.Interface;
public interface IGameService
{
    Task<Game> CreateAsync(CreateGameDto dto);
    Task<List<Game>> GetAllAsync();
}
