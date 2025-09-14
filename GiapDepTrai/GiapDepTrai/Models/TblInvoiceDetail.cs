using System;
using System.Collections.Generic;

namespace GiapDepTrai.Models;

public partial class TblInvoiceDetail
{
    public int InvoiceDetailId { get; set; }

    public int InvoiceId { get; set; }

    public int MenuItemId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal SubTotal { get; set; }

    public virtual TblInvoice Invoice { get; set; } = null!;

    public virtual TblMenuItem MenuItem { get; set; } = null!;
}
