using System;
using System.Collections.Generic;

namespace LibraryManagement.DAL.Entities;

public partial class Member
{
    public int MemberId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public DateTime JoinDate { get; set; }

    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
