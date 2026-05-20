using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AirlinesLibrary.Models;

[Table("Passenger")]
[PrimaryKey("PNR", "PassengerNo")]
public class Passenger
{
    [Column(TypeName = "CHAR(6)")]
    [ForeignKey("ReservationPNRNavigation")]
    public string? PNR { get; set; }
    public int PassengerNo { get; set; }
    [Column(TypeName = "VARCHAR(30)")]
    [Required]
    public string? PassengerName { get; set; }
    [Column(TypeName = "CHAR(1)")]
    [Required]
    public string? Gender { get; set; }
    [Required]
    public byte Age { get; set; }

    public virtual Reservation? ReservationPNRNavigation { get; set; }
}
