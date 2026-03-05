using System;
using System.Collections.Generic;

public class UniversityMember
{
    private string _name;
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrEmpty(value)) 
                throw new ArgumentException("Name cannot be empty");
            _name = value;
        }
    }
    public string MemberId { get;}
    protected List<string> ActionLog = new List<string>();

    public UniversityMember(string name, string memberId)
    {
        Name = name;
        MemberId = memberId;
    }

    public virtual void PerformDuties()
    {
        if (ActionLog.Count >= 5)
            throw new Exception("Daily limit reached");
        ActionLog.Add("University duty");
    }

    public int GetActionCount()
    {
        return ActionLog.Count;
    }
}

public class Professor : UniversityMember
{
    public Professor(string name, string memberId) : base(name, memberId)
    {
    }

    public override void PerformDuties()
    {
        if (ActionLog.Count >= 5)
            throw new Exception("Daily limit reached");
        ActionLog.Add("Professor");
        
    }

    public void ConductResearch(string topic)
    {
        ActionLog.Add(topic);
    }
    
}

public class UndergraduateStudents : UniversityMember
{
    public UndergraduateStudents(string name, string memberId) : base(name, memberId)
    {
    }

    public override void PerformDuties()
    {
        if (ActionLog.Count >= 5)
            throw new Exception("Daily limit reached");
        ActionLog.Add("All work completed");
    }
}

public class GraduateStudents : UndergraduateStudents
{
    public GraduateStudents(string name, string memberId) : base(name, memberId)
    {
    }

    public override void PerformDuties()
    {
        base.PerformDuties();
        ActionLog.Add("Graduate students");
    }
}
public class UniversityRegistrator
{
    private List<UniversityMember> members = new List<UniversityMember>();
    public void AddMember(UniversityMember member)
    {
        members.Add(member);
    }

    public void ExecuteAllDuties()
    {
        foreach (var member in members)
        {
            member.PerformDuties();
        }
    }

    public int GetMemberStatistics()
    {
        int total = 0;
        foreach (var member in members)
        {
            total += member.GetActionCount();
            
        }

        return total;
    }
}

class Program
{
    static void Main(string[] args)
    {
        UniversityRegistrator reg = new UniversityRegistrator();
        Professor prof = new Professor("Alpatov", "0377");
        UndergraduateStudents student = new UndergraduateStudents("xxxtentacionxxx", "0337");
        GraduateStudents grad = new GraduateStudents("canye west", "777");

        reg.AddMember(prof);
        reg.AddMember(student);
        reg.AddMember(grad);
        reg.ExecuteAllDuties();

        Console.WriteLine("Total actions: " + reg.GetMemberStatistics());
    }
}