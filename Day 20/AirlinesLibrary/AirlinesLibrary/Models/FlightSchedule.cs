using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AirlinesLibrary.Models;

[Table("FlightSchedule")]
[PrimaryKey("FlightNo", "FlightDate")]
public class FlightSchedule
{
    [Column(TypeName = "CHAR(6)")]
    [ForeignKey("FlightNoNavigation")]
    public string? FlightNo { get; set; }
    public DateTime FlightDate { get; set; }
    public DateTime DepartTime { get; set; }
    public DateTime ArriveTime { get; set; }

    public virtual Flight? FlightNoNavigation { get; set; }
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
