using System;
using System.Collections.Generic;

namespace GiapDepTrai.Models;

public partial class TblReservation
{
    public int ReservationId { get; set; }

    public int CustomerId { get; set; }

    public int TableId { get; set; }

    public DateTime ReservationTime { get; set; }

    public int NumberOfGuests { get; set; }

    public string? Status { get; set; }

    public string? Notes { get; set; }

    public virtual TblCustomer Customer { get; set; } = null!;

    public virtual TblTable Table { get; set; } = null!;
}
