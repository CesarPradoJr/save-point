using SavePoint.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavePoint.Application.Interface;
public interface ILibraryService
{
    Task AddGameAsync(int userId, AddGameToLibraryDto dto);
}
