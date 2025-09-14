using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GiapDepTrai.Models;
/*Khong duoc pha OK!!!*/
public partial class QlChuoiNhaHang1Context : DbContext
{
    public QlChuoiNhaHang1Context()
    {
    }

    public QlChuoiNhaHang1Context(DbContextOptions<QlChuoiNhaHang1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<TblAccount> TblAccounts { get; set; }

    public virtual DbSet<TblAdminMenu> TblAdminMenus { get; set; }

    public virtual DbSet<TblBranch> TblBranches { get; set; }

    public virtual DbSet<TblCategory> TblCategories { get; set; }

    public virtual DbSet<TblCustomer> TblCustomers { get; set; }

    public virtual DbSet<TblEmployee> TblEmployees { get; set; }

    public virtual DbSet<TblEmployeeOrder> TblEmployeeOrders { get; set; }

    public virtual DbSet<TblEmployeeOrderDetail> TblEmployeeOrderDetails { get; set; }

    public virtual DbSet<TblInvoice> TblInvoices { get; set; }

    public virtual DbSet<TblInvoiceDetail> TblInvoiceDetails { get; set; }

    public virtual DbSet<TblInvoicePromotion> TblInvoicePromotions { get; set; }

    public virtual DbSet<TblMenu> TblMenus { get; set; }

    public virtual DbSet<TblMenuItem> TblMenuItems { get; set; }

    public virtual DbSet<TblNavigationHome> TblNavigationHomes { get; set; }

    public virtual DbSet<TblPayment> TblPayments { get; set; }

    public virtual DbSet<TblPromotion> TblPromotions { get; set; }

    public virtual DbSet<TblReservation> TblReservations { get; set; }

    public virtual DbSet<TblSlideHome> TblSlideHomes { get; set; }

    public virtual DbSet<TblStoryHome> TblStoryHomes { get; set; }

    public virtual DbSet<TblTable> TblTables { get; set; }

    public virtual DbSet<TblTableType> TblTableTypes { get; set; }

    public virtual DbSet<TblManagerBranch> TblManagerBranches { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-9TBUNRN;Initial Catalog=QL_Chuoi_Nha_Hang1;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblAccount>(entity =>
        {
            entity.HasKey(e => e.AccountId).HasName("PK__tblAccou__349DA5866BAF9571");

            entity.ToTable("tblAccount");

            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.PassWords).HasMaxLength(250);
            entity.Property(e => e.Roles).HasMaxLength(50);
            entity.Property(e => e.UserName).HasMaxLength(50);
        });

        modelBuilder.Entity<TblAdminMenu>(entity =>
        {
            entity.HasKey(e => e.AdmenuId).HasName("PK__tblAdmin__39139EBD6526398C");

            entity.ToTable("tblAdminMenus");

            entity.Property(e => e.AdmenuId).HasColumnName("ADMenuID");
            entity.Property(e => e.ActionName).HasMaxLength(50);
            entity.Property(e => e.AdmenuName)
                .HasMaxLength(20)
                .HasColumnName("ADMenuName");
            entity.Property(e => e.AreaName).HasMaxLength(50);
            entity.Property(e => e.ControllerName).HasMaxLength(50);
            entity.Property(e => e.Icon).HasMaxLength(50);
            entity.Property(e => e.Idname)
                .HasMaxLength(50)
                .HasColumnName("IDName");
            entity.Property(e => e.ItemTaget).HasMaxLength(50);
            entity.Property(e => e.Link).HasMaxLength(250);
            entity.Property(e => e.ParentId).HasColumnName("ParentID");
            entity.Property(e => e.Roles).HasMaxLength(50);
        });

        modelBuilder.Entity<TblBranch>(entity =>
        {
            entity.HasKey(e => e.BranchId).HasName("PK__tblBranc__A1682FA5191BD799");
            entity.ToTable("tblBranches");
            entity.Property(e => e.BranchId).HasColumnName("BranchID");
            entity.Property(e => e.BranchName).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(15);
            entity.Property(e => e.StatusBranch)
                .HasMaxLength(20)
                .HasDefaultValue("Hoạt động");

            entity.HasMany(d => d.Employees).WithMany(p => p.Branches)
                .UsingEntity<TblManagerBranch>(
                    r => r.HasOne(m => m.Employee).WithMany()
                        .HasForeignKey(m => m.EmployeeId)
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__tblManage__Emplo__47DBAE45"),
                    l => l.HasOne(m => m.Branch).WithMany()
                        .HasForeignKey(m => m.BranchId)
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__tblManage__Branc__46E78A0C"),
                    j =>
                    {
                        j.HasKey(m => new { m.BranchId, m.EmployeeId }).HasName("PK__tblManag__A6C52B5A17467AD7");
                        j.ToTable("tblManagerBranch");
                        j.Property(m => m.BranchId).HasColumnName("BranchID");
                        j.Property(m => m.EmployeeId).HasColumnName("EmployeeID");
                    });
        });

        modelBuilder.Entity<TblCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__tblCateg__19093A2B59272378");

            entity.ToTable("tblCategories");

            entity.HasIndex(e => e.CategoryName, "UQ__tblCateg__8517B2E054B7D385").IsUnique();

            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.CategoryName).HasMaxLength(100);
        });

        modelBuilder.Entity<TblCustomer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__tblCusto__A4AE64B81EB7191F");

            entity.ToTable("tblCustomers");

            entity.HasIndex(e => e.Phone, "UQ__tblCusto__5C7E359EE4D1E68E").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__tblCusto__A9D10534A220FC12").IsUnique();

            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.Phone).HasMaxLength(15);
        });

        modelBuilder.Entity<TblEmployee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__tblEmplo__7AD04FF1E4E63ECE");

            entity.ToTable("tblEmployees");

            entity.HasIndex(e => e.Phone, "UQ__tblEmplo__5C7E359E1A89A23E").IsUnique();

            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.BranchId).HasColumnName("BranchID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(15);
            entity.Property(e => e.Position).HasMaxLength(50);

            entity.HasOne(d => d.Branch).WithMany(p => p.TblEmployees)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("FK__tblEmploy__Branc__440B1D61");
        });

        modelBuilder.Entity<TblEmployeeOrder>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__tblEmplo__C3905BAF8C718683");

            entity.ToTable("tblEmployeeOrder");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.BranchId).HasColumnName("BranchID");
            entity.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.OrderTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Chờ xử lý");
            entity.Property(e => e.TableId).HasColumnName("TableID");

            entity.HasOne(d => d.Branch).WithMany(p => p.TblEmployeeOrders)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("FK__tblEmploy__Branc__5CD6CB2B");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblEmployeeOrders)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK__tblEmploy__Emplo__5DCAEF64");

            entity.HasOne(d => d.Table).WithMany(p => p.TblEmployeeOrders)
                .HasForeignKey(d => d.TableId)
                .HasConstraintName("FK__tblEmploy__Table__5EBF139D");
        });

        modelBuilder.Entity<TblEmployeeOrderDetail>(entity =>
        {
            entity.HasKey(e => e.OrderDetailId).HasName("PK__tblEmplo__D3B9D30C4350D324");

            entity.ToTable("tblEmployeeOrderDetails");

            entity.Property(e => e.OrderDetailId).HasColumnName("OrderDetailID");
            entity.Property(e => e.MenuItemId).HasColumnName("MenuItemID");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.OrderId).HasColumnName("OrderID");

            entity.HasOne(d => d.MenuItem).WithMany(p => p.TblEmployeeOrderDetails)
                .HasForeignKey(d => d.MenuItemId)
                .HasConstraintName("FK__tblEmploy__MenuI__6383C8BA");

            entity.HasOne(d => d.Order).WithMany(p => p.TblEmployeeOrderDetails)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK__tblEmploy__Order__628FA481");
        });

        modelBuilder.Entity<TblInvoice>(entity =>
        {
            entity.HasKey(e => e.InvoiceId).HasName("PK__tblInvoi__D796AAD514C3EA63");

            entity.ToTable("tblInvoices");

            entity.Property(e => e.InvoiceId).HasColumnName("InvoiceID");
            entity.Property(e => e.DiscountAmount)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.FinalAmount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.InvoiceDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Order).WithMany(p => p.TblInvoices)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK__tblInvoic__Order__41EDCAC5");
        });

        modelBuilder.Entity<TblInvoiceDetail>(entity =>
        {
            entity.HasKey(e => e.InvoiceDetailId).HasName("PK__tblInvoi__1F1578F143B7B4CD");

            entity.ToTable("tblInvoiceDetails");

            entity.Property(e => e.InvoiceDetailId).HasColumnName("InvoiceDetailID");
            entity.Property(e => e.InvoiceId).HasColumnName("InvoiceID");
            entity.Property(e => e.MenuItemId).HasColumnName("MenuItemID");
            entity.Property(e => e.SubTotal).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.Invoice).WithMany(p => p.TblInvoiceDetails)
                .HasForeignKey(d => d.InvoiceId)
                .HasConstraintName("FK__tblInvoic__Invoi__75A278F5");

            entity.HasOne(d => d.MenuItem).WithMany(p => p.TblInvoiceDetails)
                .HasForeignKey(d => d.MenuItemId)
                .HasConstraintName("FK__tblInvoic__MenuI__76969D2E");
        });

        modelBuilder.Entity<TblInvoicePromotion>(entity =>
        {
            entity.HasKey(e => e.InvoicePromotionId).HasName("PK__tblInvoi__BA366FFD74831C87");

            entity.ToTable("tblInvoicePromotions");

            entity.Property(e => e.InvoicePromotionId).HasColumnName("InvoicePromotionID");
            entity.Property(e => e.DiscountApplied).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.InvoiceId).HasColumnName("InvoiceID");
            entity.Property(e => e.PromotionId).HasColumnName("PromotionID");
            entity.HasOne(d => d.Promotion).WithMany(p => p.TblInvoicePromotions)
                .HasForeignKey(d => d.PromotionId)
                .HasConstraintName("FK__tblInvoic__Promo__07C12930");
        });

        modelBuilder.Entity<TblMenu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("PK__tblMenus__C99ED250156B0DC8");

            entity.ToTable("tblMenus");

            entity.Property(e => e.MenuId).HasColumnName("MenuID");
            entity.Property(e => e.ActionName).HasMaxLength(50);
            entity.Property(e => e.ControllerName).HasMaxLength(50);
            entity.Property(e => e.Link).HasMaxLength(250);
            entity.Property(e => e.MenuName).HasMaxLength(20);
            entity.Property(e => e.ParentId).HasColumnName("ParentID");
        });

        modelBuilder.Entity<TblMenuItem>(entity =>
        {
            entity.HasKey(e => e.MenuItemId).HasName("PK__tblMenuI__8943F70247A71D4F");

            entity.ToTable("tblMenuItems");

            entity.Property(e => e.MenuItemId).HasColumnName("MenuItemID");
            entity.Property(e => e.BranchId).HasColumnName("BranchID");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(255)
                .HasColumnName("ImageURL");
            entity.Property(e => e.IsAvailable).HasDefaultValue(false);
            entity.Property(e => e.ItemName).HasMaxLength(150);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Branch).WithMany(p => p.TblMenuItems)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("FK__tblMenuIt__Branc__5629CD9C");

            entity.HasOne(d => d.Category).WithMany(p => p.TblMenuItems)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__tblMenuIt__Categ__571DF1D5");
        });

        modelBuilder.Entity<TblNavigationHome>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tblNavigation_Home");

            entity.Property(e => e.Nav1).HasMaxLength(50);
            entity.Property(e => e.Nav2).HasMaxLength(50);
            entity.Property(e => e.Nav3).HasMaxLength(50);
            entity.Property(e => e.NavigationId).HasColumnName("NavigationID");
            entity.Property(e => e.PicNav1).HasMaxLength(250);
            entity.Property(e => e.PicNav2).HasMaxLength(250);
            entity.Property(e => e.PicNav3).HasMaxLength(250);
        });

        modelBuilder.Entity<TblPayment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__tblPayme__9B556A58EA099D18");

            entity.ToTable("tblPayments");

            entity.Property(e => e.PaymentId).HasColumnName("PaymentID");
            
            entity.Property(e => e.InvoiceId).HasColumnName("InvoiceID");
            entity.Property(e => e.PaymentDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);

           
        });

        modelBuilder.Entity<TblPromotion>(entity =>
        {
            entity.HasKey(e => e.PromotionId).HasName("PK__tblPromo__52C42F2FA094B17D");

            entity.ToTable("tblPromotions");

            entity.Property(e => e.PromotionId).HasColumnName("PromotionID");
            entity.Property(e => e.DiscountType).HasMaxLength(50);
            entity.Property(e => e.DiscountValue).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MinOrderAmount)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PromotionName).HasMaxLength(100);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblReservation>(entity =>
        {
            entity.HasKey(e => e.ReservationId).HasName("PK__tblReser__B7EE5F04FC81EB99");

            entity.ToTable("tblReservations");

            entity.Property(e => e.ReservationId).HasColumnName("ReservationID");
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.ReservationTime).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Chờ xác nhận");
            entity.Property(e => e.TableId).HasColumnName("TableID");

            entity.HasOne(d => d.Customer).WithMany(p => p.TblReservations)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__tblReserv__Custo__0D7A0286");

            entity.HasOne(d => d.Table).WithMany(p => p.TblReservations)
                .HasForeignKey(d => d.TableId)
                .HasConstraintName("FK__tblReserv__Table__0E6E26BF");
        });

        modelBuilder.Entity<TblSlideHome>(entity =>
        {
            entity.HasKey(e => e.Slide1Id);

            entity.ToTable("tblSlide_Home");

            entity.Property(e => e.Slide1Id).HasColumnName("Slide1ID");
            entity.Property(e => e.Contents1).HasColumnType("ntext");
            entity.Property(e => e.Contents2).HasColumnType("ntext");
            entity.Property(e => e.Img1).HasMaxLength(250);
            entity.Property(e => e.Img2).HasMaxLength(250);
            entity.Property(e => e.Title1).HasMaxLength(50);
            entity.Property(e => e.Title2).HasMaxLength(50);
        });

        modelBuilder.Entity<TblStoryHome>(entity =>
        {
            entity.HasKey(e => e.StoryId);

            entity.ToTable("tblStory_Home");

            entity.Property(e => e.StoryId).HasColumnName("StoryID");
            entity.Property(e => e.Contents1).HasColumnType("ntext");
            entity.Property(e => e.Contents2).HasColumnType("ntext");
            entity.Property(e => e.MainContents).HasColumnType("ntext");
            entity.Property(e => e.Pic1).HasMaxLength(150);
            entity.Property(e => e.Pic2).HasMaxLength(150);
            entity.Property(e => e.Title1).HasMaxLength(50);
            entity.Property(e => e.Title2).HasMaxLength(50);
        });

        modelBuilder.Entity<TblTable>(entity =>
        {
            entity.HasKey(e => e.TableId).HasName("PK__tblTable__7D5F018E0663EAE2");

            entity.ToTable("tblTable");

            entity.Property(e => e.TableId).HasColumnName("TableID");
            entity.Property(e => e.BranchId).HasColumnName("BranchID");
            entity.Property(e => e.TableName).HasMaxLength(50);
            entity.Property(e => e.TableTypeId).HasColumnName("TableTypeID");

            entity.HasOne(d => d.Branch).WithMany(p => p.TblTables)
                .HasForeignKey(d => d.BranchId)
                .HasConstraintName("FK__tblTable__Branch__4E88ABD4");

            entity.HasOne(d => d.TableType).WithMany(p => p.TblTables)
                .HasForeignKey(d => d.TableTypeId)
                .HasConstraintName("FK__tblTable__TableT__4D94879B");
        });

        modelBuilder.Entity<TblTableType>(entity =>
        {
            entity.HasKey(e => e.TableTypeId).HasName("PK__tblTable__2B99D0998CCDC1F3");

            entity.ToTable("tblTableType");

            entity.Property(e => e.TableTypeId).HasColumnName("TableTypeID");
            entity.Property(e => e.TypeName).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
