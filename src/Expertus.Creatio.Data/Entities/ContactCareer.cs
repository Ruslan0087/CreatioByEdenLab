namespace Expertus.Creatio.Data.Entities;

public partial record ContactCareer
{
    public void Actualize(Job? job, bool isActual)
    {
        Job = job;
        Current = isActual;
        Primary = isActual;
        DueDate = isActual ? null : DateTime.UtcNow;
    }
}
