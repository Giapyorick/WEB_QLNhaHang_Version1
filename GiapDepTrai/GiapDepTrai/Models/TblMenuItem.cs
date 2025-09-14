using System;
using System.Collections.Generic;

namespace GiapDepTrai.Models;

public partial class TblMenuItem
{
    public int MenuItemId { get; set; }

    public string ItemName { get; set; } = null!;

    public string? Descriptions { get; set; }

    public decimal? Price { get; set; }

    public int? CategoryId { get; set; }

    public string? ImageUrl { get; set; }

    public bool? IsAvailable { get; set; }

    public int? BranchId { get; set; }

    public virtual TblBranch? Branch { get; set; }

    public virtual TblCategory? Category { get; set; }

    public virtual ICollection<TblEmployeeOrderDetail> TblEmployeeOrderDetails { get; set; } = new List<TblEmployeeOrderDetail>();

    public virtual ICollection<TblInvoiceDetail> TblInvoiceDetails { get; set; } = new List<TblInvoiceDetail>();
}
