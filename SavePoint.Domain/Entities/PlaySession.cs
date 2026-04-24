using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SavePoint.Domain.Entities;
public class PlaySession
{
    public int Id { get; set; }
    public int UserGameId { get; set; }
    public UserGame UserGame { get; set; }
    public DateTime Date { get; set; }
    public int HoursPlayed { get; set; }
}