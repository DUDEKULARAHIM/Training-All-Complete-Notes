using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirlinesLibrary.Models;

[Table("Reservation")]
public class Reservation
{
    [Key]
    [Column(TypeName = "CHAR(6)")]
    public string? PNR { get; set; }
    [Column(TypeName = "CHAR(6)")]
    public string? FlightNo { get; set; }
    public DateTime FlightDate { get; set; }
    public DateTime ReservationDate { get; set; }

    [ForeignKey("FlightNo,FlightDate")]
    public virtual FlightSchedule? FlightScheduleNavigation { get; set; }
    public virtual ICollection<Passenger> Passengers { get; set; } = new List<Passenger>();
}
