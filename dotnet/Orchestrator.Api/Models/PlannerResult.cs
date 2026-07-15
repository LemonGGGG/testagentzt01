using System.Collections.Generic;

public class PlannerResult
{
    public string ThoughtProcess { get; set; }
    public List<ExecutionPlanStep> ExecutionPlan { get; set; }
}

public class ExecutionPlanStep
{
    public int Step { get; set; }
    public string ToolToUse { get; set; }
    public ToolParameters ToolParameters { get; set; }
}

public class ToolParameters
{
    public string Instruction { get; set; }
}
