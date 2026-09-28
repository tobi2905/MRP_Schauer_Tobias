namespace MRP_Schauer.Presentation.Controllers.Interfaces;

internal interface IGet<T>
{
    protected abstract T GetById(Guid id);
    protected abstract T GetByName(string name);
    protected abstract List<T> GetAll();
}