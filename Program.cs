namespace week5_1;

class Program
{
    static void Main(string[] args)
    {
        UniversityRegistry registry = new UniversityRegistry();
        
        Professor prof = new Professor("pupupu", "007");
        UndergraduateStudent student = new UndergraduateStudent("Ivan", "123");
        GraduateStudent grad = new GraduateStudent("Maria", "456");

        registry.AddMember(prof);
        registry.AddMember(student);
        registry.AddMember(grad);
        
        Console.WriteLine("Testing daily limit");
        for (int i = 0; i < 6; i++)
        {
            registry.ExecuteAllDuties();
        }

        Console.WriteLine("\nStatistics");
        Console.WriteLine(registry.GetMemberStatistics());
    }
}

// 1. Базовий клас
public abstract class UniversityMember
{
    public int GetActionCount() => ActionLog.Count;
    private string _name;
    public string Name 
    { 
        get => _name; 
        private set 
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("cannot be empty");
            _name = value;
        }
    }

    public string MemberId { get; }

    protected List<string> ActionLog { get; } = new List<string>();

    public UniversityMember(string name, string memberId)
    {
        Name = name; 
        MemberId = memberId;
    }

    public virtual void PerformDuties()
    {
        if (ActionLog.Count >= 5)
        {
            throw new InvalidOperationException($"\n{Name} has reached the daily limit of 5 actions.");
        }
    }
}

// 2.Derived Classes
public class Professor : UniversityMember
{
    public Professor(string name, string id) : base(name, id) { }

    public override void PerformDuties()
    {
        base.PerformDuties(); // Перевірка ліміту в базовому класі
        ActionLog.Add("Lecture delivered");
        Console.WriteLine($"\n{Name} delivered a lecture.");
    }

    public void ConductResearch(string topic)
    {
        Console.WriteLine($"\n{Name} is researching: {topic}");
    }
}

public class UndergraduateStudent : UniversityMember
{
    public UndergraduateStudent(string name, string id) : base(name, id) { }

    public override void PerformDuties()
    {
        base.PerformDuties();
        ActionLog.Add("Lab work completed");
        Console.WriteLine($"\n{Name} completed lab work.");
    }
}

public class GraduateStudent : UndergraduateStudent
{
    public GraduateStudent(string name, string id) : base(name, id) { }

    public override void PerformDuties()
    {
        base.PerformDuties(); // Виконує логіку бакалавра
        ActionLog.Add("Thesis research update");
        Console.WriteLine($"\n{Name} updated thesis research.");
    }
}

// 3. Management Class
public class UniversityRegistry
{
    private List<UniversityMember> _members = new List<UniversityMember>();

    public void AddMember(UniversityMember m) => _members.Add(m);

    public void ExecuteAllDuties()
    {
        foreach (var member in _members)
        {
            try { member.PerformDuties(); }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError for {member.Name}: {ex.Message}");
            }
            
        }
    }

    public string GetMemberStatistics()
    {
        int totalActions = _members.Sum(m => m.GetActionCount());
        return $"\nA summary of total actions performed across all members: {totalActions}";
    }
}