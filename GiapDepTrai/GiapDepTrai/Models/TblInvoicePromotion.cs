using System;
using System.Collections.Generic;

namespace GiapDepTrai.Models;

public partial class TblInvoicePromotion
{
    public int InvoicePromotionId { get; set; }

    public int InvoiceId { get; set; }

    public int PromotionId { get; set; }

    public decimal DiscountApplied { get; set; }

    public virtual TblInvoice Invoice { get; set; } = null!;

    public virtual TblPromotion Promotion { get; set; } = null!;
}
