using System;
using System.Collections.Generic;

public abstract class Membership
{
    public int MembershipId { get; set; }
    public string MemberName { get; set; }
    public decimal MonthlyFee { get; set; }
    public bool IsActive { get; set; }
    public int TotalVisitsUsed { get; set; }

    protected Membership(int id, string name, decimal monthlyFee, bool isActive, int totalVisitsUsed = 0)
    {
        MembershipId = id;
        MemberName = name;
        MonthlyFee = monthlyFee;
        IsActive = isActive;
        TotalVisitsUsed = totalVisitsUsed;
    }

    public override string ToString()
    {
        return $"{MembershipId}, {MemberName}, {MonthlyFee:C}, Active: {IsActive}, Visits: {TotalVisitsUsed}";
    }
}

public class BasicMembership : Membership
{
    public int MonthlyVisitsAllowed { get; set; }
    public bool IncludesGroupClasses { get; set; }

    public BasicMembership(int id, string name, decimal monthlyFee, bool isActive,
                           int monthlyVisitsAllowed, bool includesGroupClasses, int totalVisitsUsed = 0)
        : base(id, name, monthlyFee, isActive, totalVisitsUsed)
    {
        MonthlyVisitsAllowed = monthlyVisitsAllowed;
        IncludesGroupClasses = includesGroupClasses;
    }

    public override string ToString()
    {
        return $"{base.ToString()}, Allowed Visits: {MonthlyVisitsAllowed}, Group Classes: {IncludesGroupClasses}";
    }
}

public class PremiumMembership : Membership
{
    public int PersonalTrainingSessions { get; set; }
    public bool HasSaunaAccess { get; set; }

    public PremiumMembership(int id, string name, decimal monthlyFee, bool isActive,
                             int personalTrainingSessions, bool hasSaunaAccess, int totalVisitsUsed = 0)
        : base(id, name, monthlyFee, isActive, totalVisitsUsed)
    {
        PersonalTrainingSessions = personalTrainingSessions;
        HasSaunaAccess = hasSaunaAccess;
    }

    public override string ToString()
    {
        return $"{base.ToString()}, PT Sessions: {PersonalTrainingSessions}, Sauna: {HasSaunaAccess}";
    }
}

public interface IMembershipReport
{
    void PrintAllMembersData();
    int GetTotalVisitsByAllMembers();
}

public class MembershipReport : IMembershipReport
{
    private readonly List<Membership> _memberships;

    public MembershipReport(List<Membership> members)
    {
        _memberships = members;
    }

    public void PrintAllMembersData()
    {
        foreach (Membership member in _memberships)
        {
            Console.WriteLine(member.ToString());
        }
    }

    public int GetTotalVisitsByAllMembers()
    {
        int totalVisits = 0;
        foreach (Membership member in _memberships)
        {
            totalVisits += member.TotalVisitsUsed;
        }
        return totalVisits;
    }
}